using C360.AI.Bot.Attributes;
using C360.AI.Bot.Models;
using COE.AI.Flow.Contracts.Conversation;
using COE.AI.Flow.Models;
using COE.AI.Infra.Contracts.Caching;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;

namespace C360.AI.Bot.Controllers
{
    [EnableCors("CorsApi")]
    [Route("api/claims")]
    [ApiController]
    [C360UserAuthorize]
    public class ClaimController : ControllerBase
    {
        private ICacheProvider CacheProvider { get; set; }
        private IConversationFlowDataProvider ConversationFlowDataProvider { get; set; }

        public ClaimController(ICacheProvider cacheProvider, IConversationFlowDataProvider conversationFlowDataProvider)
        {
            this.CacheProvider = cacheProvider;
            this.ConversationFlowDataProvider = conversationFlowDataProvider;
        }

        [HttpGet("form")]
        public ActionResult<SavedUserForm> GetSavedForm([FromQuery] string formType, [FromQuery] string userId)
        {
            var errorMessage = string.Empty;
            if (string.IsNullOrEmpty(formType))
            {
                errorMessage = "The form type cannot be empty.";
            }

            else if (string.IsNullOrEmpty(userId))
            {
                errorMessage = "The user ID cannot be empty.";
            }

            if (!string.IsNullOrEmpty(errorMessage))
            {
                return BadRequest(errorMessage);
            }

            var cacheKey = $"{CacheKeyPrefixes.ConversationFormData}:{userId}:{formType}";
            var savedForm = this.CacheProvider.Get<SavedUserForm>(cacheKey);
            return Ok(savedForm);
        }

        [HttpPost("form")]
        public ActionResult SaveForm([FromQuery] string formType, [FromQuery] string userId, [FromBody] object formData)
        {
            var errorMessage = string.Empty;
            if (string.IsNullOrEmpty(formType))
            {
                errorMessage = "The form type cannot be empty.";
            }

            else if (string.IsNullOrEmpty(userId))
            {
                errorMessage = "The user ID cannot be empty.";
            }

            else if (formData == null)
            {
                errorMessage = "The form data to save cannot be empty";
            }

            if (!string.IsNullOrEmpty(errorMessage))
            {
                return BadRequest(errorMessage);
            }

            var userForm = new SavedUserForm
            {
                UserId = userId,
                FormType = formType,
                FormData = formData,
            };

            var cacheKey = $"{CacheKeyPrefixes.ConversationFormData}:{userId}:{formType}";
            this.CacheProvider.AddOrUpdate(cacheKey, () => userForm, TimeSpan.FromDays(7));
            return Ok();
        }

        [HttpDelete("form")]
        public ActionResult DeleteForm([FromQuery] string formType, [FromQuery] string userId)
        {
            var errorMessage = string.Empty;
            if (string.IsNullOrEmpty(formType))
            {
                errorMessage = "The form type cannot be empty.";
            }

            else if (string.IsNullOrEmpty(userId))
            {
                errorMessage = "The user ID cannot be empty.";
            }

            if (!string.IsNullOrEmpty(errorMessage))
            {
                return BadRequest(errorMessage);
            }

            var cacheKey = $"{CacheKeyPrefixes.ConversationFormData}:{userId}:{formType}";
            this.CacheProvider.Remove(cacheKey);
            return Ok();
        }

        [HttpGet("resumeform")]
        public string ResumeForm([FromQuery] string userId)
        {
            try
            {
                var cache = ConversationFlowDataProvider.GetCachedConversationFlow(userId,true);
                if (cache != null)
                {
                    var resumptionText = cache.Data[cache.Data.FindIndex(d => d.IsDifferentiator)]?.Value;
                    return (string)resumptionText;
                }
                else
                {
                    return string.Empty;
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
            
        }
    }
}
