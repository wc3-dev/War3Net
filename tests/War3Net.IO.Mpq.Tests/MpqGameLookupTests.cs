namespace War3Net.IO.Mpq.Tests
{
    /// <summary>
    /// Archives as the game reads them: it finds a file from the hash table slot its name hashes to, forward to the first
    /// empty slot, stepping over deleted entries; and a map's archive may have bytes before its header (World Editor's
    /// HM3W block).
    /// </summary>
    [TestClass]
    public class MpqGameLookupTests
    {
        private const ushort TableSize = 16;
        private const uint Mask = TableSize - 1;

        [TestMethod]
        public void TestHeaderFieldsAfterPreArchiveData()
        {
            using var stream = new MemoryStream();
            stream.Write(new byte[512]);
            using (MpqArchive.Create(stream, new[] { File("a.txt") }, Options(), leaveOpen: true))
            {
            }

            var bytes = stream.ToArray();
            Assert.AreEqual(MpqHeader.MpqId, BitConverter.ToUInt32(bytes, 512));
            Assert.AreEqual(32u, BitConverter.ToUInt32(bytes, 512 + 4), "header size");
            Assert.AreEqual((uint)(bytes.Length - 512), BitConverter.ToUInt32(bytes, 512 + 8), "archive size");

            stream.Position = 0;
            using var archive = MpqArchive.Open(stream);
            Assert.AreEqual(512u, archive.Header.HeaderOffset);
            Assert.AreEqual((ushort)3, archive.Header.BlockSize);
            Assert.IsTrue(archive.FileExists("a.txt"));
        }

        [TestMethod]
        public void TestFileBeyondAnEmptySlotIsNotFound()
        {
            const string name = "orphan.txt";
            var home = MpqHash.GetIndex(name, Mask);
            using var archive = Reopened(Orphan(name, (home + 1) & Mask, 0));

            Assert.IsTrue(archive.GetHashTable()[(int)home].IsEmpty);
            Assert.IsFalse(archive.FileExists(name));
            Assert.AreEqual(-1, archive.FindHashIndex(name, MpqLocale.Neutral));
        }

        [TestMethod]
        public void TestFileAfterItsCollisionsIsFound()
        {
            const string name = "orphan.txt";
            var home = MpqHash.GetIndex(name, Mask);
            using var archive = Reopened(Orphan(name, (home + 2) & Mask, 2));

            Assert.IsTrue(archive.GetHashTable()[(int)home].IsDeleted);
            Assert.IsTrue(archive.GetHashTable()[(int)((home + 1) & Mask)].IsDeleted);
            Assert.IsTrue(archive.FileExists(name));
            Assert.AreEqual((int)((home + 2) & Mask), archive.FindHashIndex(name, MpqLocale.Neutral));
        }

        [TestMethod]
        public void TestRebuiltArchiveKeepsTheGamesLookups()
        {
            var (first, second) = Colliding();
            using var originalStream = new MemoryStream();
            using (MpqArchive.Create(originalStream, new[] { File(first), File(second) }, Options(), leaveOpen: true))
            {
            }

            // Opened without a list file, so the second file's name is not known and the builder keeps it at its slot.
            originalStream.Position = 0;
            using var original = MpqArchive.Open(originalStream);
            var builder = new MpqArchiveBuilder(original);
            builder.RemoveFile(first);
            using var rebuiltStream = new MemoryStream();
            builder.SaveTo(rebuiltStream, Options(), leaveOpen: true);

            rebuiltStream.Position = 0;
            using var rebuilt = MpqArchive.Open(rebuiltStream);
            Assert.AreEqual(TableSize, rebuilt.GetHashTable().Count);
            Assert.IsFalse(rebuilt.FileExists(first));
            Assert.IsTrue(rebuilt.FileExists(second));
        }

        [TestMethod]
        public void TestHashEntryPastTheBlockTableIsNoFile()
        {
            using var stream = new MemoryStream();
            using (MpqArchive.Create(stream, new[] { File("a.txt") }, Options(), leaveOpen: true))
            {
            }

            stream.Position = 0;
            using var archive = MpqArchive.Open(stream);

            // An entry whose block index is past the block table, as some maps have: the game finds no file through it.
            var junk = Enumerable.Range(0, 100).Select(i => $"junk{i}.txt").First(name => archive.HashTable[(int)MpqHash.GetIndex(name, Mask)].IsEmpty);
            archive.HashTable[(int)MpqHash.GetIndex(junk, Mask)] = new MpqHash(junk, Mask, MpqLocale.Neutral, 7);

            Assert.IsFalse(archive.FileExists(junk));
            Assert.AreEqual(-1, archive.FindHashIndex(junk, MpqLocale.Neutral));
            Assert.IsTrue(archive.EnumerateHashes().All(hash => archive[(int)hash.BlockIndex] is not null));

            using var rebuiltStream = new MemoryStream();
            new MpqArchiveBuilder(archive).SaveTo(rebuiltStream, Options(), leaveOpen: true);

            rebuiltStream.Position = 0;
            using var rebuilt = MpqArchive.Open(rebuiltStream);
            Assert.IsTrue(rebuilt.FileExists("a.txt"));
            Assert.IsFalse(rebuilt.FileExists(junk));
        }

        [TestMethod]
        [DataRow("war3mapImported\\F\u00e4rg.txt")]
        [DataRow("\u82f1\u96c4.mdx")]
        [DataRow("\U0001f600.txt")]
        public void TestFileWithoutAnAsciiNameIsFound(string name)
        {
            using var archive = Reopened(File(name));

            Assert.IsTrue(archive.FileExists(name));
            Assert.AreEqual(0, archive.MoveMisplacedFiles(new[] { name }));

            // Its key comes from its name too.
            var secret = File(name);
            secret.TargetFlags = MpqFileFlags.Exists | MpqFileFlags.CompressedMulti | MpqFileFlags.Encrypted;
            using var encrypted = Reopened(secret);
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, Read(encrypted, name));
        }

        // Under the hash that World Editor 3.0.1 wrote for the name, and the one that War3Net 6.0.3 did.
        [TestMethod]
        [DataRow(0x3477aa6703304064UL)]
        [DataRow(0xce79c5e3cd2b9b20UL)]
        public void TestMisplacedFileIsMovedToWhereTheGameLooks(ulong hash)
        {
            const string name = "war3mapImported\\F\u00e4rg.txt";
            for (var slot = 0u; slot < TableSize; slot++)
            {
                using var archive = Reopened(MpqFile.New(new MemoryStream(new byte[] { 1, 2, 3 }), new MpqHash(hash, MpqLocale.Neutral, 0, Mask), slot, 0));
                Assert.IsFalse(archive.FileExists(name));

                Assert.AreEqual(0, archive.MoveMisplacedFiles(new[] { "a.txt", "\u00e4.txt" }));
                Assert.AreEqual(1, archive.MoveMisplacedFiles(new[] { "a.txt", name }));

                Assert.AreEqual(name, archive[0].FileName);
                Assert.AreEqual((int)MpqHash.GetIndex(name, Mask), archive.FindHashIndex(name, MpqLocale.Neutral));
                Assert.AreEqual(1, archive.EnumerateHashes().Count());
                CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, Read(archive, name));

                using var stream = new MemoryStream();
                new MpqArchiveBuilder(archive).SaveTo(stream, Options(), leaveOpen: true);
                stream.Position = 0;
                using var rebuilt = MpqArchive.Open(stream);
                CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, Read(rebuilt, name));
            }
        }

        private static byte[] Read(MpqArchive archive, string name)
        {
            using var stream = archive.OpenFile(name);
            using var bytes = new MemoryStream();
            stream.CopyTo(bytes);
            return bytes.ToArray();
        }

        private static MpqArchiveCreateOptions Options() => new()
        {
            BlockSize = 3,
            HashTableSize = TableSize,
            ListFileCreateMode = MpqFileCreateMode.None,
            AttributesCreateMode = MpqFileCreateMode.None,
        };

        private static MpqFile File(string name) => MpqFile.New(new MemoryStream(new byte[] { 1, 2, 3 }), name);

        private static MpqFile Orphan(string name, uint hashIndex, uint hashCollisions)
        {
            var hash = new MpqHash(name, Mask, MpqLocale.Neutral, 0);
            return MpqFile.New(new MemoryStream(new byte[] { 1, 2, 3 }), hash, hashIndex, hashCollisions);
        }

        private static MpqArchive Reopened(MpqFile file)
        {
            var stream = new MemoryStream();
            using (MpqArchive.Create(stream, new[] { file }, Options(), leaveOpen: true))
            {
            }

            stream.Position = 0;
            return MpqArchive.Open(stream);
        }

        // Two names whose home slot in a table of TableSize slots is the same.
        private static (string First, string Second) Colliding()
        {
            var seen = new Dictionary<uint, string>();
            for (var i = 0; ; i++)
            {
                var name = $"file{i}.txt";
                var home = MpqHash.GetIndex(name, Mask);
                if (seen.TryGetValue(home, out var first))
                {
                    return (first, name);
                }

                seen[home] = name;
            }
        }
    }
}
