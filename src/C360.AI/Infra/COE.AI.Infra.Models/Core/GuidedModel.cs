using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Infra.Models.Core
{
    public class GuidedModel
    {
        public int Id { get; set; }
        public int IntentId { get; set; }
        public string ModelName { get; set; }
        public string Description { get; set; }
        public string GuidedFlow { get; set; }
        public string DefaultAPIResponseObject { get; set; }
        public string InsertDTM { get; set; }
        public string ModifyDTM { get; set; }
        public string ModifyUserEmail { get; set; }
    }
}
