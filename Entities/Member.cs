namespace GymManagementSystemGroup03.Entities
{
    public class Member:GymUser
    {
        public string? photo { get; set; }
        public ICollection<MemberShip> MemberShipSubscriptions { get; set; } = default!;
    }
}
