using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace AppGlobusTechnology
{
    public static class DatabaseHelper
    {
        // Исправляем: одна простая строка подключения
        public static string ConnectionString =>
            @"Server=(localdb)\MSSQLLocalDB;Database=GloTechBD;Integrated Security=True;";

        public static bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка БД");
                return false;
            }
        }


    }
}
