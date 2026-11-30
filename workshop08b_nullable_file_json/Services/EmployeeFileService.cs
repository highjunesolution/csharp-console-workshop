using System;
using System.Text.Json;
using workshop08b_nullable_file_json.Models;

namespace workshop08b_nullable_file_json.Services;

public class EmployeeFileService : IEmployeeFileService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public EmployeeFileService(string filePath)
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };
    }

    public async Task SaveAsync(List<EmployeeRecord> employees)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }


        string json = JsonSerializer.Serialize(employees, _options);

        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<List<EmployeeRecord>> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new List<EmployeeRecord>();
        }

        string json = await File.ReadAllTextAsync(_filePath);

        List<EmployeeRecord>? employees = JsonSerializer.Deserialize<List<EmployeeRecord>>(
            json,
            _options
        );

        // return employees ?? new List<EmployeeRecord>();
        return employees ?? [];  // ลดรูป new List<EmployeeRecord>();
    }

}
