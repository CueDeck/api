namespace DTO
{
    // DTO partagé, accessible publiquement pour être utilisé dans les signatures publiques du contrôleur
    public class AddFixtureBody
    {
        public long ModeId { get; set; }
        public int Address { get; set; }
    }
}