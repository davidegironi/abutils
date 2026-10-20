namespace AB.Utils.EntityFramework.SampleModel.Entity
{
    public partial class comments
    {
        public int comments_id { get; set; }
        public int posts_id { get; set; }
        public string comments_text { get; set; }
        public string comments_username { get; set; }
        public string comments_email { get; set; }
        public virtual posts posts { get; set; }
    }
}
