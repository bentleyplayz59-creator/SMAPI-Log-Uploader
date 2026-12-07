using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;

namespace BentleyPlayz.SMAPI_Log_Uploader;

internal sealed class ModEntry : Mod
{
    private readonly HashSet<OptionsPage> injectedPages = new();
    private ModConfig config = new();
    private int uploadInProgress;

    public override void Entry(IModHelper helper)
    {
        this.config = helper.ReadConfig<ModConfig>();
        helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
        this.Monitor.Log("Loaded. Use the 'Upload SMAPI Log' button on the vanilla Options page.", LogLevel.Info);
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (Game1.activeClickableMenu is not GameMenu menu || menu.GetCurrentPage() is not OptionsPage page)
            return;
        if (!this.injectedPages.Add(page))
            return;
        page.options.Add(new OptionsButton("Upload SMAPI Log", this.StartUpload));
    }

    private void StartUpload()
    {
        if (Interlocked.CompareExchange(ref this.uploadInProgress, 1, 0) != 0)
        {
            this.Monitor.Log("An upload is already running.", LogLevel.Warn);
            return;
        }
        ModConfig currentConfig = this.config;
        _ = Task.Run(async () =>
        {
            try
            {
                var uploader = new GitHubLogUploader();
                string url = await uploader.UploadLatestLogAsync(currentConfig);
                this.Monitor.Log($"SMAPI log uploaded successfully: {url}", LogLevel.Info);
            }
            catch (Exception ex)
            {
                this.Monitor.Log($"Couldn't upload the SMAPI log: {ex.Message}", LogLevel.Error);
            }
            finally
            {
                Interlocked.Exchange(ref this.uploadInProgress, 0);
            }
        });
    }
}
