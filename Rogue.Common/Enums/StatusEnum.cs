namespace Rogue.Common.Enums
{
    public enum StatusEnum : int
    {
        Active = 1,
        InActive = 2,
        Deleted = 3
    }

    public class EnumModel
    {
        public int Value { get; set; }
        public string Name { get; set; }
    }

}
