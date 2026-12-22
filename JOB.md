# IoTClient 빌드 및 실행 명령어

프로젝트 루트(`d:\u02\IoTClient`)에서 PowerShell 또는 터미널을 열고 아래 명령어를 사용합니다.

## 1. 바로 실행 (개발/테스트용)
```powershell
dotnet run
```

## 2. 패키지 복원 및 빌드
```powershell
# NuGet 패키지 복원 (최초 1회 또는 패키지 변경 시)
dotnet restore

# Debug 빌드
dotnet build

# Release 빌드
dotnet build -c Release
```

*(패키지 복원 없이 빠르게 빌드할 경우 `dotnet build --no-restore` 사용)*

## 3. 배포용 실행 파일(.exe) 생성
```powershell
# 1) .NET 8 런타임이 설치된 PC용 (용량 작음)
dotnet publish -c Release -r win-x64 --self-contained false

# 2) .NET 런타임 미설치 PC에서도 실행 가능한 단일 .exe 파일 생성
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
- 생성 경로: `bin\Release\net8.0-windows\win-x64\publish\`

## 4. 주의사항
- **파일 잠금 오류(`MSB3021` / `MSB3027`)**: `IoTClient.exe`가 이미 실행 중이면 빌드가 실패하므로, 실행 중인 창을 닫고 다시 빌드하세요.
- **로컬 브로커(MQTT Server) 방화벽**: 외부 아두이노/ESP 보드가 내 PC IP(`1883` 포트)로 접속할 때 Windows 방화벽 허용 팝업이 뜨면 **액세스 허용**을 선택하세요.



## git
git tag -a v1.0.1 -m "Release v1.0.1"
git push origin v1.0.1