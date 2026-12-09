using System.Collections.Generic;
using Ehliyet.Core.Assist;
using Ehliyet.Core.Exam;
using Ehliyet.Core.Maneuvers;
using Ehliyet.Core.Vehicles;
using Ehliyet.Core.World;
using Ehliyet.Game.Cameras;
using Ehliyet.Game.Common;
using Ehliyet.Game.Settings;
using UnityEngine;

namespace Ehliyet.Game.Maneuvers
{
    /// <summary>
    /// Bir manevra sahnesinin simülasyon döngüsüne verdikleri: veri, yol, engeller, kolay kontrol
    /// yardımcısı, adım kancası, kamera ve aracın 3B yerleşimi. Döngü manevradan habersizdir.
    /// </summary>
    public abstract class ManeuverScene : MonoBehaviour
    {
        [SerializeField] private TextAsset maneuverJson;
        [SerializeField] private TextAsset rulesJson;

        public ManeuverDefinition Definition { get; private set; }
        /// <summary>Sınav kuralları ve hata kodları (rules.json).</summary>
        public ExamRules ExamRules { get; private set; }
        /// <summary>Bu denemenin hata sayımı.</summary>
        public ErrorLedger Ledger { get; private set; }
        public VehiclePose StartPose { get; protected set; }
        /// <summary>Üstten bakışta görülmesi gereken alanın sol-alt köşesi (Core düzlemi).</summary>
        public System.Numerics.Vector2 ViewMin { get; protected set; }
        public System.Numerics.Vector2 ViewMax { get; protected set; }

        /// <summary>Kolay şemanın arka planda sürdüğü aktarma tipi.</summary>
        public abstract TransmissionType AssistTransmission { get; }

        public virtual IRoadGrade Road => FlatRoad.Instance;

        /// <summary>Sinyal kolu; simülasyon döngüsü taşıt verisiyle kurar.</summary>
        public TurnSignal Signal { get; private set; }

        /// <summary>Bu denemenin sinyal ve bakış kaydı.</summary>
        public ObservationLog Observations { get; } = new ObservationLog();

        public void InitSignal(SignalDefinition definition) => Signal = new TurnSignal(definition);

        public void ToggleSignal(SignalSide side)
        {
            Signal.Toggle(side);
            Observations.RecordSignal(Signal.Side);
        }

        /// <summary>Hoca gösterimi kolu doğrudan konuma getirir.</summary>
        public void SetSignal(SignalSide side)
        {
            Signal.Set(side);
            Observations.RecordSignal(Signal.Side);
        }

        public void RecordGlance(Glance glance) => Observations.RecordGlance(glance);

        /// <summary>Her sabit adımda, kural takibinden önce: kayıt zamanı ve sinyalin kendiliğinden kapanması.</summary>
        public void StepSignal(float dt, float wheelAngle)
        {
            Observations.Advance(dt);
            if (Signal.Step(dt, wheelAngle)) Observations.RecordSignal(Signal.Side);
        }

        public void ResetObservations()
        {
            Signal.Reset();
            Observations.Clear();
        }

        /// <summary>Kabin dışındaki görünümün düğme metni ("_locked" eki kilitli hâli).</summary>
        public virtual string OutsideViewKey => "view.top";

        /// <summary>Bakışın sayıldığı aşama: üstten görünümde de omuz ve ayna düğmeleri çıkar.</summary>
        public virtual bool NeedsGlanceButtons => false;

        /// <summary>Deneme sonuçlandı (başarıyla ya da başarısızlıkla); sınav sonuç paneli için.</summary>
        public virtual bool IsAttemptEnded => false;

        /// <summary>Manevra tamamlandı (park: "Bitirdim", yokuş: kalkış).</summary>
        public virtual bool IsAttemptComplete => false;

        /// <summary>Temas çerçevesinin zeminden yüksekliği (kaldırımın üstünde görünsün).</summary>
        public virtual float ContactFrameHeight => 0f;

        /// <summary>Üstten görünüm: tekerler çarpışma izinde çizilir ve gövdenin üstünde izleri gösterilir.</summary>
        public virtual bool ShowTyreMarks => false;

        /// <summary>Sonuç panelinde hata listesinin altındaki öğretici not (ölçüler); yoksa boş.</summary>
        public virtual string ResultNote(Ehliyet.Core.Localization.ILocalizer localizer) => string.Empty;

        /// <summary>"Bitirdim"; bu manevrada yoksa bir şey yapmaz.</summary>
        public virtual void Finish()
        {
        }

        /// <summary>Manevra verisini okur; diğer her şeyden önce çağrılır.</summary>
        public ManeuverDefinition Load()
        {
            ExamRules = ExamRulesLoader.Load(rulesJson.text, rulesJson.name);
            Ledger = new ErrorLedger(ExamRules);
            return Definition = LoadDefinition(maneuverJson.text, maneuverJson.name);
        }

        protected abstract ManeuverDefinition LoadDefinition(string json, string label);

        /// <summary>Taşıt ölçülerine göre yerleşimi kurar; çarpışma engellerini döndürür.</summary>
        public abstract IReadOnlyList<Obstacle> Build(BodyDefinition body);

        public abstract IDriveAssist CreateAssist();

        public abstract ICameraMode CreateCameraMode(CameraSettings settings);

        /// <summary>Kabin görünümü; bu manevrada yoksa null.</summary>
        public virtual ICameraMode CreateCabinMode(CameraSettings settings, CabinDefinition cabin) => null;

        /// <summary>Araç başlangıca döndürüldüğünde.</summary>
        public virtual void OnReset()
        {
        }

        /// <summary>Hoca gösterimi başlamadan hemen önce (sıfırlamadan önce).</summary>
        public virtual void BeginReplay()
        {
        }

        /// <summary>Gösterimden sonraki sıfırlamada: gösterim sürücünün denemesi sayılmasın.</summary>
        public virtual void DiscardReplay()
        {
        }

        /// <summary>Her sabit simülasyon adımından sonra (kural takibi için).</summary>
        public virtual void OnStep(float dt, in VehicleState state, in DriverInputs inputs)
        {
        }

        /// <summary>Bir adımda yeni temas başladığında.</summary>
        public virtual void OnContacts(IReadOnlyList<Obstacle> began)
        {
        }

        /// <summary>Oturumun olay kaydındaki yeni kodları sayaca işler.</summary>
        public void SyncLedger()
        {
            var log = ErrorLog;
            if (log.Count < Ledger.Entries.Count) Ledger.Reset();
            for (int i = Ledger.Entries.Count; i < log.Count; i++)
                Ledger.Record(log[i]);
        }

        /// <summary>Manevra oturumunun kural kodu kaydı.</summary>
        protected virtual IReadOnlyList<string> ErrorLog => System.Array.Empty<string>();

        /// <summary>Core'daki 2B konumun sahnedeki karşılığı; eğimli sahne yükseklik ve yunuslama ekler.</summary>
        public virtual void PlaceVehicle(in VehiclePose pose, out Vector3 position, out Quaternion rotation)
        {
            position = CoreToUnity.Position(pose.RearAxle);
            rotation = CoreToUnity.Yaw(pose.Heading);
        }
    }
}
