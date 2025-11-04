namespace SpamFilter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n--- Challenge Mission: Spam Filter ---");
            RunChallengeMission();
        }
        public static void RunChallengeMission()
        {
            List<string> comments = new List<string>
                {
                "What a great article!",
                "Buy Bitcoin now!!!",
                "This really helped me, thanks",
                "Amazing offer just for you",
                "How do I sign up?"
                };

            int commentsLength = comments.Count;
            for (int i = 0; i < commentsLength; i++)
            {
                string comment = comments[commentsLength - 1 - i];
                if (comment.Contains("offer") || comment.Contains("Bitcoin"))
                {
                    comments.Remove(comment);
                }
            }

            Console.WriteLine("RunChallengeMission() has finished!");

            foreach (string comment in comments)
            {
                Console.WriteLine(comment);
            }

        }
    }
}
