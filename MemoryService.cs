using CyberSecurityAwarenessBotGUI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityAwarenessBotGUI.Services
{
   public class MemoryService
    {
        public void SaveFavouriteTopic(userProfile user, string topic)
        {
            user.FavoriteTopic = topic;
        }
        public void SaveLastTopic(userProfile user, string topic)
        {
            user.LastTopic = topic;
        }

        public string GetFavouriteTopic(userProfile user)
        {
            return user.FavoriteTopic;
        }

        public string GetLastTopic(userProfile user)
        {
            return user.LastTopic;
        }
    }
}
