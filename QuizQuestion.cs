using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityAwarenessBotGUI.Models
{
    public class QuizQuestion
    {
        public string Question { get; set; }

        public List<string> Options { get; set; }

        public string CorrectAnswer { get; set; }

        public string Explanation { get; set; }
    }
}
