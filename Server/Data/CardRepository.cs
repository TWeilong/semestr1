using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Npgsql;
using SW.Новая_папка;

namespace SW.Data
{
    public class CardRepository
    {
        private readonly string _connectionString;

        public CardRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Card> GetAll(string search = "", bool includeHidden = false)
        {
            var cards = new List<Card>();

            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            const string sql = """
                SELECT id, number, name, type, cost, hp, power,
                       upgrade_hp, upgrade_power, arena, trait,
                       keyword, rarity, set_name, set_category, aspect, artist,
                       subtitle, rules_text, is_visible,
                       EXISTS (SELECT 1 FROM card_images image WHERE image.card_id = cards.id)
                FROM cards
                WHERE (@includeHidden OR is_visible = TRUE)
                  AND (@search = '' OR name ILIKE '%' || @search || '%'
                       OR number ILIKE '%' || @search || '%')
                ORDER BY id
                """;

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("search", search.Trim());
            command.Parameters.AddWithValue("includeHidden", includeHidden);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                cards.Add(new Card
                {
                    Id = reader.GetInt32(0),
                    Number = reader.GetString(1),
                    Name = reader.GetString(2),
                    Type = reader.GetString(3),
                    Cost = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                    HP = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                    Power = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                    UpgradeHP = reader.IsDBNull(7) ? null : reader.GetInt32(7),
                    UpgradePower = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                    Arena = reader.IsDBNull(9) ? null : reader.GetString(9),
                    Trait = reader.IsDBNull(10) ? null : reader.GetString(10),
                    Keyword = reader.IsDBNull(11) ? null : reader.GetString(11),
                    Rarity = reader.IsDBNull(12) ? null : reader.GetString(12),
                    SetName = reader.IsDBNull(13) ? null : reader.GetString(13),
                    SetCategory = reader.IsDBNull(14) ? null : reader.GetString(14),
                    Aspect = reader.IsDBNull(15) ? null : reader.GetString(15),
                    Artist = reader.IsDBNull(16) ? null : reader.GetString(16),
                    Subtitle = reader.IsDBNull(17) ? null : reader.GetString(17),
                    RulesText = reader.IsDBNull(18) ? null : reader.GetString(18),
                    IsVisible = reader.GetBoolean(19),
                    HasStoredImage = reader.GetBoolean(20)
                });
            }

            return cards;
        }

        public byte[]? GetImage(int cardId, out string? contentType)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            const string sql = """
                SELECT image.image_data, image.content_type
                FROM card_images image
                JOIN cards card ON card.id = image.card_id
                WHERE image.card_id = @id AND card.is_visible = TRUE
                """;
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", cardId);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                contentType = null;
                return null;
            }

            contentType = reader.GetString(1);
            return (byte[])reader[0];
        }

        public bool SetVisibility(int id, bool isVisible)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            const string sql = "UPDATE cards SET is_visible = @is_visible WHERE id = @id AND is_visible <> @is_visible";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@is_visible", isVisible);
            command.Parameters["@id"].Value = id;
            command.Parameters["@is_visible"].Value = isVisible;
            Console.WriteLine(command.CommandText.Replace("@id",id.ToString()).Replace("@is_visible", isVisible.ToString()));
            return command.ExecuteNonQuery() > 0;
        }

        public bool Update(Card card)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            const string sql = """
                UPDATE cards
                SET number = @number,
                    name = @name,
                    type = @type,
                    cost = @cost,
                    hp = @hp,
                    power = @power,
                    upgrade_hp = @upgrade_hp,
                    upgrade_power = @upgrade_power,
                    arena = @arena,
                    trait = @trait,
                    keyword = @keyword,
                    rarity = @rarity,
                    set_name = @set_name,
                    set_category = @set_category,
                    aspect = @aspect
                WHERE id = @id
                  AND NOT EXISTS (SELECT 1 FROM cards other WHERE other.number = @number AND other.id <> @id)
                """;

            using var command = new NpgsqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", card.Id);
            command.Parameters.AddWithValue("@number", card.Number ?? "");
            command.Parameters.AddWithValue("@name", card.Name ?? "");
            command.Parameters.AddWithValue("@type", card.Type ?? "");
            command.Parameters.AddWithValue("@cost", (object?)card.Cost ?? DBNull.Value);
            command.Parameters.AddWithValue("@hp", (object?)card.HP ?? DBNull.Value);
            command.Parameters.AddWithValue("@power", (object?)card.Power ?? DBNull.Value);
            command.Parameters.AddWithValue("@upgrade_hp", (object?)card.UpgradeHP ?? DBNull.Value);
            command.Parameters.AddWithValue("@upgrade_power", (object?)card.UpgradePower ?? DBNull.Value);
            command.Parameters.AddWithValue("@arena", (object?)card.Arena ?? DBNull.Value);
            command.Parameters.AddWithValue("@trait", (object?)card.Trait ?? DBNull.Value);
            command.Parameters.AddWithValue("@keyword", (object?)card.Keyword ?? DBNull.Value);
            command.Parameters.AddWithValue("@rarity", (object?)card.Rarity ?? DBNull.Value);
            command.Parameters.AddWithValue("@set_name", (object?)card.SetName ?? DBNull.Value);
            command.Parameters.AddWithValue("@set_category", (object?)card.SetCategory ?? DBNull.Value);
            command.Parameters.AddWithValue("@aspect", (object?)card.Aspect ?? DBNull.Value);

            return command.ExecuteNonQuery() > 0;
        }

    }
}
