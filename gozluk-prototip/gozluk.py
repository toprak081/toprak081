"""AI destekli kameralı gözlük - prototip.

Enter'a bas -> kameradan kare al -> Claude açıklasın -> sesli oku.
Çıkış: q + Enter.
Gerekli: ANTHROPIC_API_KEY ortam değişkeni.
"""
import base64
import os
import sys

import anthropic
import cv2
import pyttsx3

MODEL = "claude-haiku-5-5"  # ucuz ve hızlı
KAMERA = int(os.getenv("KAMERA", "0"))
PROMPT = (
    "Görme engelli birine yardım eden bir gözlüğün kamerasısın. "
    "Görüntüde ne olduğunu Türkçe, en fazla 2 kısa cümleyle anlat. "
    "Yazı varsa oku. Önemli engel veya tehlike varsa önce onu söyle."
)

client = anthropic.Anthropic()
tts = pyttsx3.init()
tts.setProperty("rate", 170)


def kare_al(cam):
    for _ in range(5):  # otomatik pozlama otursun
        cam.read()
    ok, frame = cam.read()
    if not ok:
        raise RuntimeError("Kameradan görüntü alınamadı")
    frame = cv2.resize(frame, (640, 480))
    ok, buf = cv2.imencode(".jpg", frame, [cv2.IMWRITE_JPEG_QUALITY, 80])
    return base64.standard_b64encode(buf.tobytes()).decode()


def acikla(b64):
    r = client.messages.create(
        model=MODEL,
        max_tokens=150,
        thinking={"type": "disabled"},  # Haiku 5.5'te varsayilan acik; maliyet ve kesilme riski
        messages=[{
            "role": "user",
            "content": [
                {"type": "image", "source": {
                    "type": "base64", "media_type": "image/jpeg", "data": b64}},
                {"type": "text", "text": PROMPT},
            ],
        }],
    )
    return "".join(b.text for b in r.content if b.type == "text")


def main():
    cam = cv2.VideoCapture(KAMERA)
    if not cam.isOpened():
        sys.exit("Kamera açılamadı (KAMERA=1 deneyin)")
    print("Hazır. Enter = açıkla, q = çık")
    while input().strip().lower() != "q":
        try:
            metin = acikla(kare_al(cam))
        except Exception as e:
            metin = "Bir hata oldu."
            print("Hata:", e)
        print(">", metin)
        tts.say(metin)
        tts.runAndWait()
    cam.release()


if __name__ == "__main__":
    main()
