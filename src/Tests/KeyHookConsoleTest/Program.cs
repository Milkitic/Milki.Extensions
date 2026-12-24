using Milki.Extensions.MouseKeyHook;

namespace KeyHookConsoleTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var hook = KeyboardHookFactory.CreateRawInput();
            hook.KeyPressed += OnKeyPressed;
            Console.ReadLine();
        }

        private static void OnKeyPressed(HookModifierKeys hookModifierKeys, HookKeys hookKey, KeyAction type)
        {
            if (hookModifierKeys == HookModifierKeys.None)
            {
                Console.WriteLine(hookKey + " -> " + type);
            }
            else
            {
                Console.WriteLine(hookKey + " (" + hookModifierKeys + ")" + " -> " + type);
            }
        }
    }
}
