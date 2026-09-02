using Rappel_projets_speciaux.Models;
using System.IO;
using System.Numerics;
using System.Text.Json;

namespace Rappel_projets_speciaux.Services;

public class NhlDataImporter
{
    public async Task<List<Team>> ImportAsync()
    {
        string filePath = GetJsonFilePath();

        try
        {
            string json = await File.ReadAllTextAsync(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidOperationException(
                    $"The NHL initialization JSON file is empty. Path: {filePath}");
            }

            NhlDataJsonDto? data = JsonSerializer.Deserialize<NhlDataJsonDto>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (data is null || data.Teams.Count == 0)
            {
                throw new InvalidOperationException(
                    $"The NHL initialization JSON file is invalid or contains no teams. Path: {filePath}");
            }

            return data.Teams
                .Where(teamDto => !string.IsNullOrWhiteSpace(teamDto.Name))
                .Where(teamDto => !string.IsNullOrWhiteSpace(teamDto.Abbreviation))
                .Select(teamDto => new Team
                {
                    Name = teamDto.Name.Trim(),
                    City = teamDto.City.Trim(),
                    Abbreviation = teamDto.Abbreviation.Trim().ToUpperInvariant(),
                    Conference = teamDto.Conference.Trim(),
                    Division = teamDto.Division.Trim(),

                    Players = teamDto.Players
                        .Where(playerDto => playerDto.NhlPlayerId > 0)
                        .Where(playerDto => !string.IsNullOrWhiteSpace(playerDto.FullName))
                        .Where(playerDto => playerDto.Number >= 1 && playerDto.Number <= 99)
                        .GroupBy(playerDto => playerDto.NhlPlayerId)
                        .Select(group => group.First())
                        .OrderBy(playerDto => playerDto.Number)
                        .ThenBy(playerDto => playerDto.FullName)
                        .Select(playerDto => new Player
                        {
                            NhlPlayerId = playerDto.NhlPlayerId,
                            FullName = playerDto.FullName.Trim(),
                            Number = playerDto.Number,
                            PositionCode = playerDto.PositionCode.Trim().ToUpperInvariant()
                        })
                        .ToList()
                })
                .OrderBy(team => team.Name)
                .ToList();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Error while reading NHL JSON file.\n\nPath used:\n{filePath}\n\nOriginal error:\n{ex.Message}",
                ex);
        }
    }

    private static string GetJsonFilePath()
    {
        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "nhl-data.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"The NHL initialization JSON file was not found.\n\nExpected path:\n{filePath}",
                filePath);
        }

        return filePath;
    }

    private sealed class NhlDataJsonDto
    {
        public List<TeamJsonDto> Teams { get; set; } = new();
    }

    private sealed class TeamJsonDto
    {
        public string Name { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Abbreviation { get; set; } = string.Empty;

        public string Conference { get; set; } = string.Empty;

        public string Division { get; set; } = string.Empty;

        public List<PlayerJsonDto> Players { get; set; } = new();
    }

    private sealed class PlayerJsonDto
    {
        public int NhlPlayerId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public int Number { get; set; }

        public string PositionCode { get; set; } = string.Empty;
    }
}