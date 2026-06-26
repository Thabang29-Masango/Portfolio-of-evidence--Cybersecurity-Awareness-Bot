using System;
using System.Collections.Generic;
using System.Text;
using CyberSecurityAwarenessBotGUI.Models;
using MySql.Data.MySqlClient;

namespace CyberSecurityAwarenessBotGUI.Services
{
  public class TaskService
    {
        private DatabaseService databaseService;

        public TaskService()
        {
            databaseService = new DatabaseService();
        }

        public string AddTask(string title, string description, DateTime? reminderDate)
        {
            using (MySqlConnection connection = databaseService.GetConnection())
            {
                connection.Open();

                string query = "INSERT INTO CyberTasks (Title, Description, ReminderDate, IsCompleted) " +
                               "VALUES (@Title, @Description, @ReminderDate, false)";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Title", title);
                command.Parameters.AddWithValue("@Description", description);

                if (reminderDate == null)
                {
                    command.Parameters.AddWithValue("@ReminderDate", DBNull.Value);
                }
                else
                {
                    command.Parameters.AddWithValue("@ReminderDate", reminderDate);
                }

                command.ExecuteNonQuery();
            }

            return "Task added successfully: " + title;
        }

        public string ViewTasks()
        {
            List<CyberTask> tasks = new List<CyberTask>();

            using (MySqlConnection connection = databaseService.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM CyberTasks";

                MySqlCommand command = new MySqlCommand(query, connection);
                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    CyberTask task = new CyberTask();

                    task.Id = Convert.ToInt32(reader["Id"]);
                    task.Title = reader["Title"].ToString();
                    task.Description = reader["Description"].ToString();
                    task.IsCompleted = Convert.ToBoolean(reader["IsCompleted"]);

                    if (reader["ReminderDate"] != DBNull.Value)
                    {
                        task.ReminderDate = Convert.ToDateTime(reader["ReminderDate"]);
                    }

                    tasks.Add(task);
                }
            }

            if (tasks.Count == 0)
            {
                return "You do not have any cybersecurity tasks yet.";
            }

            string result = "Your cybersecurity tasks:\n";

            foreach (CyberTask task in tasks)
            {
                result += "\nID: " + task.Id;
                result += "\nTitle: " + task.Title;
                result += "\nDescription: " + task.Description;
                result += "\nStatus: " + (task.IsCompleted ? "Completed" : "Not completed");

                if (task.ReminderDate != null)
                {
                    result += "\nReminder: " + task.ReminderDate.Value.ToString("dd MMM yyyy");
                }
                else
                {
                    result += "\nReminder: No reminder set";
                }

                result += "\n";
            }

            return result;
        }

        public string CompleteTask(int id)
        {
            using (MySqlConnection connection = databaseService.GetConnection())
            {
                connection.Open();

                string query = "UPDATE CyberTasks SET IsCompleted = true WHERE Id = @Id";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    return "Task " + id + " marked as completed.";
                }
            }

            return "Task not found.";
        }

        public string DeleteTask(int id)
        {
            using (MySqlConnection connection = databaseService.GetConnection())
            {
                connection.Open();

                string query = "DELETE FROM CyberTasks WHERE Id = @Id";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    return "Task " + id + " deleted successfully.";
                }
            }

            return "Task not found.";
        }
    }

}

