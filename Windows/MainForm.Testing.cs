namespace REDaemon
{
    partial class MainForm
    {
        private void InitializeInputTesting()
        {
            _canvas.MouseMoved += (sender, args) =>
            {
                Program.WriteColor(
                    $"Mouse: {args.X}, {args.Y}",
                    ConsoleColor.Gray);
            };

            _canvas.MouseButtonDown += (sender, args) =>
            {
                Program.WriteColor(
                    $"Mouse Down: {args.Button}",
                    ConsoleColor.Yellow);
            };

            _canvas.KeyDown += (sender, args) =>
            {
                Program.WriteColor(
                    $"Key Down: {args.KeyCode}",
                    ConsoleColor.Cyan);
            };
        }
    }
}
