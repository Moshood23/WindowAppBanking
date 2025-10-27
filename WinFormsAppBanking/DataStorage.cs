using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace AgriculturalBankOfNigeria
{
    public static class DataStorage
    {
        // Where the data file is stored
        private static readonly string filePath = Path.Combine(Application.StartupPath, "accounts.json");

        // JSON settings for pretty printing
        private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        // ---------------- SAVE METHOD ----------------
        public static void Save()
        {
            try
            {
                // Make sure the account List exists
                if (Bank.Accounts == null)
                    Bank.Accounts = new List<Account>();

                // Convert Account objects to DTOs
                var dtoList = Bank.Accounts.Select(AccountDto.FromAccount).ToList();

                // Serialize to JSON
                string json = JsonSerializer.Serialize(dtoList, jsonOptions);

                // Write to file (overwrite existing)
                File.WriteAllText(filePath, json);

                MessageBox.Show("Accounts saved successfully!", "Save Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving accounts:\n{ex.Message}",
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- LOAD METHOD ----------------
        public static void Load()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    var dtoList = JsonSerializer.Deserialize<List<AccountDto>>(json, jsonOptions);

                    // Convert DTOs back to Account objects
                    Bank.Accounts = dtoList?.Select(dto => (Account)dto.ToAccount()).ToList() ?? new List<Account>();
                }
                else
                {
                    Bank.Accounts = new List<Account>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading accounts:\n{ex.Message}",
                    "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                Bank.Accounts = new List<Account>();
            }
        }
    }
}
