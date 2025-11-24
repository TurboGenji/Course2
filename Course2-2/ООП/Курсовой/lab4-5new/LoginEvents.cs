using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace lab4_5
{
    public static class LoginEvents
    {
        // Tunneling
        public static readonly RoutedEvent PreviewLoginEvent = EventManager.RegisterRoutedEvent(
            "PreviewLogin", RoutingStrategy.Tunnel, typeof(RoutedEventHandler), typeof(LoginEvents));

        public static void AddPreviewLoginHandler(DependencyObject d, RoutedEventHandler handler)
        {
            if (d is UIElement uie)
                uie.AddHandler(PreviewLoginEvent, handler);
        }

        public static void RemovePreviewLoginHandler(DependencyObject d, RoutedEventHandler handler)
        {
            if (d is UIElement uie)
                uie.RemoveHandler(PreviewLoginEvent, handler);
        }

        // Bubbling
        public static readonly RoutedEvent LoginBubbleEvent = EventManager.RegisterRoutedEvent(
            "LoginBubble", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(LoginEvents));

        public static void AddLoginBubbleHandler(DependencyObject d, RoutedEventHandler handler)
        {
            if (d is UIElement uie)
                uie.AddHandler(LoginBubbleEvent, handler);
        }

        public static void RemoveLoginBubbleHandler(DependencyObject d, RoutedEventHandler handler)
        {
            if (d is UIElement uie)
                uie.RemoveHandler(LoginBubbleEvent, handler);
        }
    }
}
