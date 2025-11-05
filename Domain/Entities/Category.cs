using System.Text.Json.Serialization;
using FinancePatternsApp.Domain.Enums;

namespace FinancePatternsApp.Domain.Entities
{
    /// <summary>категория операции - имя и тип (доход/расход)</summary>
    public sealed class Category
    {
        public Guid Id { get; }
        public string Name { get; private set; }
        public FlowType Type { get; }

        /// <summary>конструктор</summary>
        public Category(Guid id, string name, FlowType type)
        {
            Id = id;
            Name = name;
            Type = type;
        }

        /// <summary>создать новую категорию</summary>
        public Category(string name, FlowType type) : this(Guid.NewGuid(), name, type) {}

        /// <summary>переименовать категорию</summary>
        public void Rename(string newName)
        {
            if (!string.IsNullOrWhiteSpace(newName))
            {
                Name = newName;
            }
        }
    }
}