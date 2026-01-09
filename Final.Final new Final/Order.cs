namespace Final
{
    internal class Order
    {
        public int Id;
        public int From;
        public int To;
        public int Pay;
        public int EnergyCost;
        public int DeadlineDay;
        public bool Delivered;

        public Order(int id, int from, int to, int pay, int energyCost, int deadlineDay)
        {
            Id = id;
            From = from;
            To = to;
            Pay = pay;
            EnergyCost = energyCost;
            DeadlineDay = deadlineDay;
            Delivered = false;
        }

        public string ToDisplayString(string[] stops)        /*gpt efendi burayı yazdı*/
        {
            string status = Delivered ? "DELIVERED" : "PENDING";
            return $"#ID:{Id} | {stops[From]} -> {stops[To]} | Pay:{Pay} | Cost:{EnergyCost} energy | Deadline: Day {DeadlineDay} | {status}";
        }
    }
}
