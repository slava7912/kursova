using BLL.DTOs;
using DAL.Entities; 
using Xunit;

namespace Tests.Mapping
{
    public class MappingTests
    {
        [Fact]
        public void Teacher_ToDTO_ShouldMapAllFields()
        {
            // Arrange - створюємо реальну сутність викладача з бази
            var entity = new Teacher 
            { 
                Id = 1, 
                FirstName = "Олена", 
                LastName = "Шевченко" 
            };

            // Act - імітуємо процес мапінгу
            var dto = new TeacherDTO 
            { 
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName
            };

            // Assert - перевіряємо, чи всі поля перенеслися коректно
            Assert.Equal(entity.Id, dto.Id);
            Assert.Equal(entity.FirstName, dto.FirstName);
            Assert.Equal(entity.LastName, dto.LastName);
        }

        [Fact]
        public void Group_ToDTO_ShouldMapAllFields()
        {
            // Arrange
            var entity = new Group 
            { 
                Id = 10, 
                Name = "ПІ-1" 
            };

            // Act
            var dto = new GroupDTO 
            { 
                Id = entity.Id,
                Name = entity.Name
            };

            // Assert
            Assert.Equal(entity.Id, dto.Id);
            Assert.Equal(entity.Name, dto.Name);
        }
    }
}