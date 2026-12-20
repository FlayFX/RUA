using System;
using System.IO;
using NUnit.Framework;

namespace Porto.Tests
{
    public sealed class ArchivesTests : WorldFixture
    {
        string folder;
        Storage disk;
        string Root => Path.Combine(folder, "Archives");

        [SetUp]
        public void NewStorage()
        {
            string temp = Path.Combine(Path.GetTempPath(), "RuaArchives-" + Guid.NewGuid().ToString("N"));
            Assert.That(Directory.Exists(temp), Is.False);
            folder = temp;
            disk = new Storage(folder);
        }

        [TearDown]
        public void CleanStorage()
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        [Test]
        public void RestoreKeepsTheOriginalBytesAndEachMembersPropertyAfterSlotReuse()
        {
            Game.unlocked = true;
            Game.org = "La crique";
            var guest = Game.Join("B");
            guest.cash = 40;
            guest.Toggle(Member.Branding);
            Purchase(guest, Chair);
            Game.Transfer(Host, 55);
            disk.Save(Game, 1);
            Game.day = 2;
            disk.Save(Game, 1);
            string path = disk.FileAt(1);
            File.AppendAllText(path, "\n");
            File.Copy(path + ".bak", path + ".prev");
            File.WriteAllText(path + ".tmp", "{");
            string[] suffixes = { "", ".bak", ".prev", ".tmp" };
            var original = Array.ConvertAll(suffixes, suffix => File.ReadAllBytes(path + suffix));
            disk.Archive(1, disk.Load(1));
            Assert.That(disk.Exists(1), Is.False);
            Assert.That(disk.FreeSlot(), Is.EqualTo(1));

            Game.title = "Un autre monde";
            disk.Save(Game, 1);
            disk = new Storage(folder);
            var entries = disk.Archives();
            Assert.That(entries.Length, Is.EqualTo(1));
            Assert.That(entries[0].title, Is.EqualTo("La jetée"));
            Assert.That(entries[0].org, Is.EqualTo("La crique"));
            Assert.That(entries[0].day, Is.EqualTo(2));
            Assert.That(entries[0].archivedAt.Kind, Is.EqualTo(DateTimeKind.Local));
            Assert.That(disk.Restore(entries[0]), Is.EqualTo(2));
            Assert.That(disk.Load(1).title, Is.EqualTo(Game.title));
            var restored = disk.Load(2, out bool rescued);
            Assert.That(rescued, Is.False);
            Assert.That(restored.owner, Is.EqualTo("A"));
            Assert.That(restored.table, Is.EqualTo(55));
            Assert.That(restored.Person("B").cash, Is.EqualTo(40 - World.Cost[Chair]));
            Assert.That(restored.Person("B").denied, Is.EqualTo(Member.Branding));
            Assert.That(restored.At("B", 0).kind, Is.EqualTo(Chair));
            Assert.That(File.ReadAllBytes(disk.FileAt(2)), Is.EqualTo(original[0]));
            Assert.That(File.ReadAllBytes(disk.FileAt(2) + ".bak"), Is.EqualTo(original[0]));
            string archive = Path.Combine(Directory.GetDirectories(Root)[0], Path.GetFileName(path));
            for (int i = 0; i < suffixes.Length; i++)
                Assert.That(File.ReadAllBytes(archive + suffixes[i]), Is.EqualTo(original[i]));
        }

        [Test]
        public void FullOrReservedSlotsBlockRestoreAndImportUntilAnotherWorldIsArchived()
        {
            for (int n = 1; n <= 5; n++)
            {
                Game.title = "Port " + n;
                disk.Save(Game, n);
            }
            disk.ExportSlot(2);
            Assert.That(disk.FreeSlot(), Is.Zero);
            Assert.That(disk.Import(), Is.Zero);
            disk.Archive(3, disk.Load(3));
            var first = disk.Archives()[0];
            using (new Storage(folder).Acquire(3, true))
            {
                Assert.That(disk.Restore(first), Is.Zero);
                Assert.That(disk.Import(), Is.Zero);
            }
            Assert.That(disk.Import(), Is.EqualTo(3));
            Assert.That(disk.Restore(first), Is.Zero);
            Directory.SetCreationTimeUtc(Directory.GetDirectories(Root)[0], DateTime.UtcNow.AddDays(-1));
            disk.Archive(5, disk.Load(5));
            var entries = disk.Archives();
            Assert.That(entries.Length, Is.EqualTo(2));
            Assert.That(entries[0].title, Is.EqualTo("Port 5"));
            Assert.That(entries[1].title, Is.EqualTo("Port 3"));
            Assert.That(disk.Restore(first), Is.EqualTo(5));
            Assert.That(disk.Load(5).title, Is.EqualTo("Port 3"));
            Assert.That(disk.Load(3).title, Is.EqualTo("Port 2 • copie"));
            Assert.That(disk.FreeSlot(), Is.Zero);
        }

        [Test]
        public void OpenWorldAndChangeInvisibleInTheMenuBothCancelArchive()
        {
            disk.Save(Game, 1);
            var displayed = disk.Load(1);
            var other = new Storage(folder);
            using (other.Acquire(1))
                Assert.Catch<IOException>(() => disk.Archive(1, displayed));
            Host.cash--;
            other.Save(Game, 1);
            Assert.Throws<InvalidDataException>(() => disk.Archive(1, displayed));
            Assert.That(disk.Load(1).Person("A").cash, Is.EqualTo(Host.cash));
            Assert.That(disk.Archives(), Is.Empty);
        }

        [TestCase("{", true)]
        [TestCase("{\"version\":99}", false)]
        public void NeverArchiveARescuedWorldOrAFutureVersion(string invalid, bool rescued)
        {
            disk.Save(Game, 1);
            File.WriteAllText(disk.FileAt(1), invalid);
            var selected = disk.Load(1, out bool recovered);
            Assert.That(recovered, Is.EqualTo(rescued));
            Assert.Throws<InvalidDataException>(() => disk.Archive(1, selected ?? Game));
            Assert.That(File.ReadAllText(disk.FileAt(1)), Is.EqualTo(invalid));
            Assert.That(disk.Read(disk.FileAt(1) + ".bak").title, Is.EqualTo(Game.title));
            Assert.That(disk.Archives(), Is.Empty);
        }

        [Test]
        public void FailedMoveReturnsTheBackupAndDoesNotPublishAPartialArchive()
        {
            disk.Save(Game, 1);
            string path = disk.FileAt(1);
            var backup = File.ReadAllBytes(path + ".bak");
            Directory.CreateDirectory(path + ".tmp");
            Assert.Catch<IOException>(() => disk.Archive(1, Game));
            Assert.That(disk.Archives(), Is.Empty);
            Assert.That(File.ReadAllBytes(path + ".bak"), Is.EqualTo(backup));
            Assert.That(disk.Load(1).title, Is.EqualTo(Game.title));
            Directory.Delete(path + ".tmp");
            disk.Archive(1, Game);
            Assert.That(disk.Archives().Length, Is.EqualTo(1));
        }

        [Test]
        public void BlockedBackupDoesNotLeaveAHalfRestoredWorld()
        {
            disk.Save(Game, 1);
            disk.Archive(1, Game);
            var selected = disk.Archives()[0];
            string backup = disk.FileAt(1) + ".bak";
            Directory.CreateDirectory(backup);
            Assert.Catch<IOException>(() => disk.Restore(selected));
            Assert.That(disk.Load(1), Is.Null);
            Directory.Delete(backup);
            Assert.That(disk.Restore(selected), Is.EqualTo(1));
            Assert.That(disk.Archives().Length, Is.EqualTo(1));
        }

        [Test]
        public void ForeignOrReplacedArchiveCannotFillAnEmptySlot()
        {
            disk.Save(Game, 1);
            disk.Archive(1, Game);
            var selected = disk.Archives()[0];
            var other = new Storage(Path.Combine(folder, "other"));
            Assert.Throws<InvalidDataException>(() => other.Restore(selected));
            Host.cash--;
            other.Save(Game, 1);
            string archive = Path.Combine(Directory.GetDirectories(Root)[0], Path.GetFileName(disk.FileAt(1)));
            File.Copy(other.FileAt(1), archive, true);
            Assert.Throws<InvalidDataException>(() => disk.Restore(selected));
            File.WriteAllText(archive, "{");
            Assert.That(disk.Archives(), Is.Empty);
            Assert.Throws<InvalidDataException>(() => disk.Restore(selected));
            Assert.That(disk.FreeSlot(), Is.EqualTo(1));
            Assert.That(disk.Read(archive + ".bak").title, Is.EqualTo(Game.title));
        }
    }
}
