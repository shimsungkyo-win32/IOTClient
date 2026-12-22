import json
import paho.mqtt.client as mqtt

BROKER_HOST = "192.168.0.10"
BROKER_PORT = 1883
CLIENT_ID = "py_iot_device_01"
USERNAME = "user01"
PASSWORD = "1234"
CMD_TOPIC = "user01/device/01/cmd"
STATUS_TOPIC = "user01/device/01/status"

def on_connect(client, userdata, flags, reason_code, properties):
    if reason_code == 0:
        print("MQTT 브로커 연결 성공")
        client.subscribe(CMD_TOPIC, qos=1)  # 구독
    else:
        print(f"브로커 접속 실패: {reason_code}")

def on_message(client, userdata, msg):
    raw_data = msg.payload.decode("utf-8")
    print(f"수신 [{msg.topic}]: {raw_data}")

    try:
        cmd = json.loads(raw_data)
    except json.JSONDecodeError as e:
        print(f"JSON 파싱 에러: {e}")
        return

    pump = cmd.get("pump", "")
    target_temp = cmd.get("target_temp", 0)

    if pump == "ON":
        print("[동작] 펌프 릴레이 ON")
    elif pump == "OFF":
        print("[동작] 펌프 릴레이 OFF")

    if target_temp > 0:
        print(f"[설정] 목표 온도를 {target_temp}도로 변경")

    # 발행 (처리 결과 ACK 응답)
    ack = json.dumps({"pump": pump, "result": "OK"})
    client.publish(STATUS_TOPIC, ack, qos=0, retain=False)

client = mqtt.Client(
    callback_api_version=mqtt.CallbackAPIVersion.VERSION2,
    client_id=CLIENT_ID,
)
client.username_pw_set(USERNAME, PASSWORD)
client.on_connect = on_connect
client.on_message = on_message

client.connect(BROKER_HOST, BROKER_PORT, keepalive=60)

try:
    client.loop_forever()
except KeyboardInterrupt:
    print("\n프로그램 종료")
    client.disconnect()