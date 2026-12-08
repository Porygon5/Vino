using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinoWpfApp.Services;

namespace VinoTest
{
    // public NotificationType Type
    // {
    //     get => _type;
    //     set { _type = value; OnPropertyChanged(); OnPropertyChanged(nameof(BackgroundColor)); OnPropertyChanged(nameof(Icon)); }
    // }

    public class NotificationServiceTest
    {
        [Theory]
        [InlineData(NotificationType.Success)]
        [InlineData(NotificationType.Error)]
        [InlineData(NotificationType.Warning)]
        public void NotificationItem_ShouldReturnCorrectIconAndColor(
        NotificationType type)
        {
            var item = new NotificationItem { Type = type };

            Assert.PropertyChanged(item, "Type", () => item.Type = type);
            Assert.PropertyChanged(item, "Icon", () => item.Type = type);
            Assert.PropertyChanged(item, "BackgroundColor", () => item.Type = type);
        }
    }
}
