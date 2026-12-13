namespace ROC.Models
{
    public class TestQuestion
    {
        public Vehicle Vehicle { get; set; }
        public SightType SightType { get; set; }

        public TestQuestion(Vehicle vehicle, SightType sightType)
        {
            Vehicle = vehicle;
            SightType = sightType;
        }
    }
}
