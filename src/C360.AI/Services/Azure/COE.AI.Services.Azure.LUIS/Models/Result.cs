using System.Collections.Generic;

namespace COE.AI.Services.Azure.LanguageService.Models
{
    public class Result
    {

        /// <summary>
        ///     Gets or sets the entities extracted from the utterance.
        /// </summary>
        public IList<Entity> Entities;
    }
}
