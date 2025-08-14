namespace MediaHive.Models
{
    public class Rating
    {
        public int RatingId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int MediaId { get; set; }
        public Media Media { get; set; }

        public int RatingValue { get; set; }  // Avoids conflict with class name
    }
}
