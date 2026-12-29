using CET2007_Assignment.Models;

namespace CET2007_Assignment.Data;

public interface ITaskRepository
{
    List<Project> Load();
    void Save(List<Project> projects);
}