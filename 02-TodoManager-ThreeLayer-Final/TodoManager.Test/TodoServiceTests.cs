using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using TodoManager_ThreeLayer_Final;

namespace TodoManager.Test
{
    [TestFixture]
    internal class TodoServiceTests
    {
        private string filePath;
        private TodoService service;

        [SetUp]
        public void SetUp()
        {
            filePath = "test-todos.json";

            if(File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileStorage fileStorage = new FileStorage(filePath);
            service = new TodoService(fileStorage);

            
        }

        [TearDown]
         public void TearDown()
         {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
         }

        [Test]
        public void Add_WhenDataValid_AddTodos()
        {
            //act
            service.Add("Първа задача", "математика", DateTime.Today.AddDays(1));
            service.Add("Втора задача", "математика", DateTime.Today.AddDays(1));

            var todos = service.GetAll();

            Assert.That(todos.Count, Is.EqualTo(2));
            Assert.That(todos[1].Title, Is.EqualTo("Втора задача"));
            Assert.That(todos[0].Id, Is.EqualTo(1));
        }
    }
}
