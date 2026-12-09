using NanaDressup.Core;
using NUnit.Framework;

namespace NanaDressup.Core.Tests
{
    public class OutfitTests
    {
        private static readonly SlotId Top = new SlotId("top");
        private static readonly SlotId Bottom = new SlotId("bottom");

        private static readonly GarmentSpec TankTop = new GarmentSpec(new GarmentId("tank-top"), Top);
        private static readonly GarmentSpec BandTee = new GarmentSpec(new GarmentId("band-tee"), Top);
        private static readonly GarmentSpec PleatedSkirt = new GarmentSpec(new GarmentId("pleated-skirt"), Bottom);
        private static readonly GarmentSpec Dress = new GarmentSpec(new GarmentId("dress"), Top, Bottom);

        [Test]
        public void EquippingIntoAnEmptySlotWearsTheGarment()
        {
            var outfit = new Outfit();

            var change = outfit.Toggle(TankTop);

            Assert.That(outfit.IsWearing(TankTop.Id), Is.True);
            Assert.That(change.Equipped, Is.EqualTo(TankTop.Id));
            Assert.That(change.Removed, Is.Empty);
        }

        [Test]
        public void EquippingIntoAnOccupiedSlotReplacesThePreviousGarment()
        {
            var outfit = new Outfit();
            outfit.Toggle(TankTop);

            var change = outfit.Toggle(BandTee);

            Assert.That(outfit.IsWearing(BandTee.Id), Is.True);
            Assert.That(outfit.IsWearing(TankTop.Id), Is.False);
            Assert.That(change.Removed, Is.EqualTo(new[] { TankTop.Id }));
        }

        [Test]
        public void AGarmentOccupyingSeveralSlotsRemovesEveryOverlappingGarment()
        {
            var outfit = new Outfit();
            outfit.Toggle(TankTop);
            outfit.Toggle(PleatedSkirt);

            var change = outfit.Toggle(Dress);

            Assert.That(outfit.Worn, Is.EquivalentTo(new[] { Dress.Id }));
            Assert.That(change.Removed, Is.EquivalentTo(new[] { TankTop.Id, PleatedSkirt.Id }));
        }

        [Test]
        public void EquippingDoesNotTouchGarmentsInOtherSlots()
        {
            var outfit = new Outfit();
            outfit.Toggle(PleatedSkirt);

            outfit.Toggle(TankTop);

            Assert.That(outfit.IsWearing(PleatedSkirt.Id), Is.True);
        }

        [Test]
        public void ClickingAWornGarmentTakesItOff()
        {
            var outfit = new Outfit();
            outfit.Toggle(TankTop);

            var change = outfit.Toggle(TankTop);

            Assert.That(outfit.IsWearing(TankTop.Id), Is.False);
            Assert.That(change.Equipped, Is.Null);
            Assert.That(change.Removed, Is.EqualTo(new[] { TankTop.Id }));
        }
    }
}
