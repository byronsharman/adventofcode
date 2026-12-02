{
  inputs = {
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";
    flake-utils.url = "github:numtide/flake-utils";
  };

  outputs = inputs:
    inputs.flake-utils.lib.eachDefaultSystem (system:
      let
        pkgs = (import (inputs.nixpkgs) { inherit system; });
      in {
        devShell = pkgs.mkShell {
          packages = with pkgs; [
            csharp-ls
            dotnet-sdk_11
          ];
          # csharp-ls targets .NET 10, but its wrapper uses the dotnet on PATH (11)
          DOTNET_ROLL_FORWARD = "Major";
          shellHook = ''
            git config core.hooksPath .githooks
          '';
        };
      }
    );
}
