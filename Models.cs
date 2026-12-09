using System;

namespace MongolHeritage
{
    public class UserInfo
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public int TotalPoints { get; set; }
        public int SolvedCount { get; set; }
        public bool IsAdmin { get; set; }
    }

    public class HeritageItem
    {
        public int ItemID { get; set; }
        public string ItemType { get; set; }
        public string ContentText { get; set; }
        public string AnswerText { get; set; }
        public string HintText { get; set; }
        public int PointValue { get; set; }
    }

    public class AnswerResult
    {
        public bool Correct { get; set; }
        public bool AlreadySolved { get; set; }
        public int PointsAwarded { get; set; }
        public string CorrectAnswer { get; set; }
    }

    public class LeaderRow
    {
        public int RankNo { get; set; }
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public int TotalPoints { get; set; }
        public int SolvedCount { get; set; }
    }

    public interface IRefreshable
    {
        void RefreshData();
    }

    public static class Session
    {
        public static UserInfo User { get; set; }
        public static event Action Changed;

        public static void Reload()
        {
            if (User == null) return;
            UserInfo fresh = AuthService.GetById(User.UserID);
            if (fresh != null) User = fresh;
            Changed?.Invoke();
        }
    }
}
