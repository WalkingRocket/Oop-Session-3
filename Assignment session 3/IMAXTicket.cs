namespace Assignment_session_3;

internal class IMAXTicket : Ticket
{
    private bool Is3D;

    public bool Is3D1
    {
        get { return Is3D; }
        set { Is3D = value; }
    }

    public IMAXTicket(string movieName, decimal price, bool is3D)
        : base(movieName, price)
    {
        this.Is3D1 = is3D;

        if (is3D)
        {
            this.Price += 30m;
        }
    }

    public override string ToString()
    {
        return base.ToString() + $", Is 3D: {Is3D1}";
    }
}
