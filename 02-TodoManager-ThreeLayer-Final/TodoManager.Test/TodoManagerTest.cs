using NUnit.Framework;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using TodoManager_ThreeLayer_Final;

namespace TodoManager.Test
{
    [TestFixture]
    public class TodoManagerTest
    {

        private TodoItem todo;
        [SetUp]
        public void SetUp()
        {
            todo = new TodoItem(1,"hsagdjag", "", DateTime.Today    );
        }

        [TestCase(-1, true, true)]
        [TestCase(-1, false, false)]
        [TestCase(1, false, false)]
        [TestCase(1, true, true)]
        [TestCase(0, false, false)]
        [TestCase(0, true, true)]


        public void Deserialize_WithDifferentDueDates_PreservesCompletionStatus(
            int dayFromToday,
            bool savedStatus,
            bool expectedStatus
            )
        {
            //Arrange
            DateTime dueDate = DateTime.Today.AddDays(dayFromToday);

            string json = JsonSerializer.Serialize(new
            {
                Id = 1,
                Title = "Учебна задача",
                Description = "Подготовка за контролно",
                DueDate = dueDate,
                IsCompleted = savedStatus

            }
            );


            //Act
            TodoItem? todo = JsonSerializer.Deserialize<TodoItem>(json);


            //Assert
            Assert.That(todo, Is.Not.Null);
            Assert.That(todo!.IsCompleted, Is.EqualTo(expectedStatus));
            Assert.That(todo.DueDate, Is.EqualTo(dueDate));
        }

        [Test]  
          public void Completed_WhenActive_MarksAsCompleted()
          {
            todo.Completed();

            Assert.That(todo.IsCompleted, Is.True);
          }

        public void Completed_WhenAlreadyCompletd_ThrowsException()
        {
            todo.Completed();

            Assert.Throws<InvalidOperationException>(() => todo.Completed());
        }

        
    }
}
