using System.Collections.ObjectModel;

public class Authenticator
{
    private class EyeColor
    {
        public readonly string Blue = "blue";
        public readonly string Green = "green";
        public readonly string Brown = "brown";
        public readonly string Hazel = "hazel";
        public readonly string Grey = "grey";
    }

    public Authenticator(Identity admin)
    {
        this.admin = admin;
    }

    private Identity admin;

    private readonly IDictionary<string, Identity> developers
        = new Dictionary<string, Identity>
        {
            ["Bertrand"] = new Identity
            {
                Email = "bert@ex.ism",
                EyeColor = "blue"
            },

            ["Anders"] = new Identity
            {
                Email = "anders@ex.ism",
                EyeColor = "brown"
            }
        };

    public Identity Admin
    {
        get { return admin; }
        private set { admin = value; }
    }

    public IDictionary<string, Identity> GetDevelopers()
    {
        return new ReadOnlyDictionary<string, Identity>(developers);
    }
}

public struct Identity
{
    public string Email { get; set; }

    public string EyeColor { get; set; }
}
