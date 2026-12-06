using System.IO;
using System.Linq;
using Ehliyet.Core.Data;
using Ehliyet.Core.Modes;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Ehliyet.Core.Tests.Modes
{
    public class DrivingModeCatalogTests
    {
        private static string Json() => File.ReadAllText("Assets/Data/modes.json");

        private static JObject Parsed() => JObject.Parse(Json());

        [Test]
        public void RealFile_Loads_WithFourModesInMenuOrder()
        {
            var catalog = DrivingModeCatalogLoader.Load(Json());

            Assert.That(catalog.Modes.Select(m => m.Id), Is.EqualTo(new[] { "teacher", "practice", "exam", "exam-day" }));
            Assert.That(catalog.Default.Id, Is.EqualTo("teacher"));
        }

        [Test]
        public void Teacher_ShowsCoaching_StartsFromTop_AndIsRecommended()
        {
            var teacher = DrivingModeCatalogLoader.Load(Json()).Find("teacher");

            Assert.That(teacher.StartView, Is.EqualTo(StartView.TopDown));
            Assert.That(teacher.ShowCoaching, Is.True);
            Assert.That(teacher.ViewLocked, Is.False);
            Assert.That(teacher.UseExamWaitTime, Is.False);
            Assert.That(teacher.ShowExamResult, Is.False);
            Assert.That(teacher.Recommended, Is.True);
        }

        [Test]
        public void Practice_StartsInCabin_WithoutCoaching_AndKeepsViewFree()
        {
            var practice = DrivingModeCatalogLoader.Load(Json()).Find("practice");

            Assert.That(practice.StartView, Is.EqualTo(StartView.Cabin));
            Assert.That(practice.ShowCoaching, Is.False);
            Assert.That(practice.ViewLocked, Is.False);
            Assert.That(practice.AllowSkipWait, Is.True);
            Assert.That(practice.ShowExamResult, Is.False);
        }

        [Test]
        public void Exam_LocksView_UsesExamWait_AndShowsResult()
        {
            var exam = DrivingModeCatalogLoader.Load(Json()).Find("exam");

            Assert.That(exam.StartView, Is.EqualTo(StartView.Cabin));
            Assert.That(exam.ViewLocked, Is.True);
            Assert.That(exam.ShowCoaching, Is.False);
            Assert.That(exam.UseExamWaitTime, Is.True);
            Assert.That(exam.ShowExamResult, Is.True);
        }

        [Test]
        public void Exam_KeepsThe30SecondWait_ButItCanBeSkippedFromTheStart()
        {
            var catalog = DrivingModeCatalogLoader.Load(Json());

            Assert.That(catalog.Find("exam").UseExamWaitTime, Is.True);
            Assert.That(catalog.Find("exam").AllowSkipWait, Is.True);
            Assert.That(catalog.Find("exam").SkipWaitFromStart, Is.True);
        }

        [Test]
        public void TeacherAndPractice_SkipWaitOnlyOnRetry()
        {
            var catalog = DrivingModeCatalogLoader.Load(Json());

            foreach (var id in new[] { "teacher", "practice" })
            {
                Assert.That(catalog.Find(id).AllowSkipWait, Is.True, id);
                Assert.That(catalog.Find(id).SkipWaitFromStart, Is.False, id);
            }
        }

        [Test]
        public void SkipFromStartWithoutAllowSkip_Throws()
        {
            var root = Parsed();
            root["modes"][2]["allowSkipWait"] = false; // exam: skipWaitFromStart hâlâ açık

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void MissingSkipFromStartFlag_Throws()
        {
            var root = Parsed();
            ((JObject)root["modes"][0]).Remove("skipWaitFromStart");

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void ExamDay_IsLocked_AndNeverTheDefault()
        {
            var catalog = DrivingModeCatalogLoader.Load(Json());

            Assert.That(catalog.Find("exam-day").Locked, Is.True);
            Assert.That(catalog.Default.Locked, Is.False);
        }

        [Test]
        public void UnknownId_Throws()
        {
            var catalog = DrivingModeCatalogLoader.Load(Json());

            Assert.Throws<DataException>(() => catalog.Find("yok"));
        }

        [Test]
        public void DuplicateId_Throws()
        {
            var root = Parsed();
            root["modes"][1]["id"] = "teacher";

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void MissingFlag_Throws()
        {
            var root = Parsed();
            ((JObject)root["modes"][0]).Remove("showCoaching");

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void FlagAsNumber_Throws()
        {
            var root = Parsed();
            root["modes"][0]["viewLocked"] = 1;

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void UnknownStartView_Throws()
        {
            var root = Parsed();
            root["modes"][0]["startView"] = "yan";

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void LockedViewFromTop_Throws()
        {
            var root = Parsed();
            root["modes"][0]["viewLocked"] = true; // teacher üstten açılıyor

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void TwoRecommended_Throws()
        {
            var root = Parsed();
            root["modes"][1]["recommended"] = true;

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void DefaultMissing_OrUnknown_Throws()
        {
            var missing = Parsed();
            missing.Remove("default");
            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(missing.ToString()));

            var unknown = Parsed();
            unknown["default"] = "yok";
            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(unknown.ToString()));
        }

        [Test]
        public void DefaultLocked_Throws()
        {
            var root = Parsed();
            root["default"] = "exam-day";

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void EmptyModes_Throws()
        {
            var root = Parsed();
            root["modes"] = new JArray();

            Assert.Throws<DataException>(() => DrivingModeCatalogLoader.Load(root.ToString()));
        }

        [Test]
        public void EveryNameAndDescriptionKey_ExistsInTurkishFile()
        {
            var tr = JObject.Parse(File.ReadAllText("Assets/Data/Localization/tr.json"));
            var strings = (JObject)tr["strings"];
            foreach (var mode in DrivingModeCatalogLoader.Load(Json()).Modes)
            {
                Assert.That(strings.ContainsKey(mode.NameKey), Is.True, mode.NameKey);
                Assert.That(strings.ContainsKey(mode.DescriptionKey), Is.True, mode.DescriptionKey);
            }
        }
    }
}
