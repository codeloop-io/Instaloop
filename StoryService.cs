using instaloop.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Supabase.Postgrest.Constants;

namespace instaloop
{
    public class StoryService
    {
        private readonly Supabase.Client _supabaseClient;

        public StoryService(Supabase.Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public async Task<List<Story>> GetOtherUsersActiveStories()
        {
            try
            {
                Debug.WriteLine($"Текущий ID пользователя: {GlobalUserData.CurrentUser.UserId}");

                var response = await _supabaseClient
                    .From<Story>()
                    .Select("*")
                    .Filter("user_id", Operator.NotEqual, GlobalUserData.CurrentUser.UserId.ToString())
                    .Order("created_at", Ordering.Descending)
                    .Get();

                var stories = response.Models;

                foreach (var story in stories)
                {
                    Debug.WriteLine($"ID истории: {story.StoryId}, ID пользователя: {story.UserId}");
                }

                return stories;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка в GetOtherUsersActiveStories: {ex.Message}");
                Debug.WriteLine($"Трассировка стека: {ex.StackTrace}");
                throw;
            }
        }

        public async Task CreateStory(string mediaUrl)
        {
            var story = new Story
            {
                UserId = GlobalUserData.CurrentUser.UserId,
                MediaUrl = mediaUrl,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };

            await _supabaseClient.From<Story>().Insert(story);
        }
    }
}