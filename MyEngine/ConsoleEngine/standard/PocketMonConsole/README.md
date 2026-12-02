# PocketMonConsole

`ConsoleEngine` 기반의 콘솔 포켓몬 스타일 RPG 프로젝트입니다.

## 실행 방법
1. .NET 8.0 SDK가 설치된 환경에서 압축을 풉니다.
2. 터미널에서 프로젝트 폴더로 이동한 뒤 아래 명령어를 실행합니다:
   ```bash
   dotnet run
   ```
3. 단일 실행 파일(.exe)로 빌드하려면 아래 명령어를 사용하세요:
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
   ```
