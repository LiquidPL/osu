// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace osu.Game.Online
{
    public class DevelopmentEndpointConfiguration : EndpointConfiguration
    {
        public DevelopmentEndpointConfiguration()
        {
            // WebsiteUrl = APIUrl = @"https://dev.ppy.sh";
            // APIClientSecret = @"3LP2mhUrV89xxzD1YKNndXHEhWWCRLPNKioZ9ymT";
            // APIClientID = "5";
            WebsiteUrl = APIUrl = @"http://localhost:8080";
            APIClientSecret = @"1YOiz2o4gTn1pNTXU1FAki372yiasKjXXgq5MF4d";
            APIClientID = "4";
            // SpectatorUrl = $@"{APIUrl}/signalr/spectator";
            // MultiplayerUrl = $@"{APIUrl}/signalr/multiplayer";
            // MetadataUrl = $@"{APIUrl}/signalr/metadata";
            // BeatmapSubmissionServiceUrl = $@"{APIUrl}/beatmap-submission";
            const string spectator_server_root_url = @"http://localhost:8081";
            SpectatorUrl = $@"{spectator_server_root_url}/spectator";
            MultiplayerUrl = $@"{spectator_server_root_url}/multiplayer";
            MetadataUrl = $@"{spectator_server_root_url}/metadata";
            BeatmapSubmissionServiceUrl = @"http://localhost:5089";
        }
    }
}
