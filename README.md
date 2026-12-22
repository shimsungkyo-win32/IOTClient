# IoT Client

아두이노(ESP32/ESP8266) 시리얼 통신, MQTT 클라이언트, 로컬 MQTT 브로커, 가상 IoT 장비 시뮬레이터를 **하나의 가벼운 Windows 데스크톱 앱**에 통합한 올인원 IoT 통신 테스트 도구입니다.

---

## 주요 기능

### 1. 아두이노 직접 통신 (Serial)
- USB로 PC에 연결된 COM 포트 자동 검색 및 새로고침
- Baud Rate 선택 (`9600`, `19200`, `38400`, `57600`, `115200`)
- 줄바꿈 옵션(`None`, `\n`, `\r\n`) 및 `Enter` 키 즉시 전송
- 타임스탬프(`[HH:mm:ss.fff]`)와 방향(`[TX]`, `[RX]`, `[SYS]`, `[ERR]`) 로그 및 `.txt` 파일 저장

### 2. 브로커 통신 (MQTT Client)
- 외부 또는 로컬 MQTT 브로커 접속 (Host, Port, Client ID, Username/Password)
- 토픽별 QoS(`0`, `1`, `2`) 구독 / 구독 해제 및 구독 목록 관리
- Retain 옵션 포함 메시지 발행 및 JSON Payload 자동 들여쓰기(`Pretty JSON`)

### 3. 로컬 브로커 (MQTT Server)
- Mosquitto 등 별도 브로커 설치 없이 **PC 자체를 MQTT 브로커로 실행**
- 선택적 Username/Password 인증 지원 (미입력 시 익명 접속 허용)
- 현재 접속 중인 클라이언트 목록 및 전체 브로커 트래픽 실시간 모니터링
- 브로커에서 연결된 클라이언트로 직접 메시지 발행

### 4. IOT 장비 (가상 IoT 디바이스 시뮬레이터)
- Python 예제([docs/iot.py](docs/iot.py))와 호환되는 가상 IoT 장비 역할 수행
- 제어 토픽(`CMD`) 구독 후 JSON 명령(`pump`, `target_temp`) 파싱 및 상태 배지 업데이트
- 수신 시 상태 토픽(`Status`)으로 자동 ACK 응답(`{"pump": "...", "result": "OK"}`) 발행

---

## 기술 스택

- **Framework**: .NET 8 / C# / Windows Forms
- **Serial**: `System.IO.Ports` (8.0.0)
- **MQTT**: `MQTTnet` (4.3.7.1207 — Client & Embedded Server)
- **JSON**: `System.Text.Json`

---

## 실행 및 빌드 방법

### 요구 사항
- Windows 10 / 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### 바로 실행
```powershell
dotnet run
```

### 릴리즈 삭제
```powershell
dotnet clean
dotnet clean -c Release
```

### 배포용 실행 파일(`.exe`) 빌드
```powershell
# .NET 8 런타임이 설치된 PC용 단일 .exe
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true

# .NET 런타임 미설치 PC에서도 실행 가능한 독립형 단일 .exe
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
생성 위치: `bin\Release\net8.0-windows\win-x64\publish\`

---

## 빠른 테스트 시나리오 (외부 장비 없이 테스트)
1. **로컬 브로커 (MQTT Server)** 탭에서 `서버 시작` 클릭
2. **IOT 장비** 탭에서 Host를 `localhost`로 두고 `연결` 클릭
3. **브로커 통신 (MQTT)** 탭에서 `localhost:1883`으로 연결 후:
   - `user01/device/01/status` 구독
   - `user01/device/01/cmd` 토픽으로 `{"pump": "ON", "target_temp": 26}` 발행
4. **IOT 장비** 탭의 펌프 상태 변경 및 자동 ACK 응답 수신 확인

---

## 프로젝트 구조
```text
IoTClient/
├── IoTClient.csproj       # 프로젝트 및 NuGet 패키지 설정
├── Program.cs             # 애플리케이션 진입점
├── Form1.cs / Designer.cs # 4개 탭 메인 UI 및 이벤트 처리
├── SerialService.cs       # 시리얼 포트 송수신 서비스
├── MqttService.cs         # MQTT 클라이언트 서비스
├── MqttBrokerService.cs   # 내장 MQTT 브로커 서버 서비스
├── AppSettings.cs         # 로컬 settings.json 설정 저장/불러오기
└── docs/
    └── iot.py             # Python paho-mqtt 연동 참조 예제
```
