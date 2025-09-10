namespace KaizenStore
{
    [System.Serializable]
    public class Transaction
    {
        public string txId;
        public string status; // "pending", "confirmed", "failed"
        public string itemId;
        public int amount;
    }
}
