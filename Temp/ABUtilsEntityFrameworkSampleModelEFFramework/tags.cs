using System.Collections.Generic;

namespace AB.Utils.EntityFramework.SampleModel.Entity
{
    public partial class tags
    {
        public tags()
        {
            poststotags = new HashSet<poststotags>();
        }

        public int tags_id { get; set; }
        public string tags_name { get; set; }
        public virtual ICollection<poststotags> poststotags { get; set; }
    }
}
