namespace ConsoleApp7
{
    class Money
    {
        public int _dollars;
        public int _cents;
        public Money(int dollars, int cents)
        {
            _dollars = dollars;
            _cents = cents;
            BalanceMoney();
        }
        protected void BalanceMoney()
        {
            if (_cents >= 100)
            {
                _dollars += _cents / 100;
                _cents %= 100;
            }
            if (_cents < 0)
            {
                _dollars -= 1;
                _cents += 100;
            }
            if (_dollars < 0) _dollars = 0;
        }
        public virtual void Print()
        {
            Console.WriteLine($"{_dollars} dollars and {_cents} cents");
        }
    }
    class Product : Money
    {
        public string _name;
        public Product(string name, int dollars, int cents) : base(dollars, cents)
        {
            _name = name;
        }
        public void DecreasePrice(int dollars, int cents)
        {
            _cents -= cents;
            _dollars -= dollars;
            BalanceMoney();
        }
        public override void Print()
        {
            Console.WriteLine($"{_name}: {_dollars} dollars and {_cents} cents");
        }
    }
}