// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Newtonsoft.Json;
using System.Collections.Generic;

namespace COE.AI.Services.Azure.LanguageService.Models
{
    public class Entity
    {

        /// <summary>
        /// Gets or sets the category of the entity, as defined in LUIS.
        /// </summary>
        [JsonProperty("category")]
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets text, as defined in LUIS.
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        ///     Gets or sets offset, as defined in LUIS.
        /// </summary>
        [JsonProperty("offset")]
        public int Offset { get; set; }


        /// <summary>
        ///     Gets or sets length, as defined in LUIS.
        /// </summary>
        [JsonProperty("length")]
        public int Length { get; set; }


        /// <summary>
        ///     Gets or sets confidence score, as defined in LUIS.
        /// </summary>
        [JsonProperty("confidenceScore")]
        public float ConfidenceScore { get; set; }


        /// <summary>
        ///     Gets or sets unmatched properties from the message are deserialized this collection
        /// </summary>
        [JsonExtensionData]
        public IDictionary<string, object> ExtraInformation { get; set; }
    }
}
