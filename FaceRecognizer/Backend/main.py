from fastapi import FastAPI
from pydantic import BaseModel
from contextlib import asynccontextmanager
from datetime import datetime
from Recognizer import recognizer
import os, base64, asyncio
app = FastAPI()
#Create and ensure the image vault sent from C# MAUI 
os.makedirs("ImageFromC#/RegisterFace",exist_ok=True)
os.makedirs("ImageFromC#/CheckAttendance",exist_ok=True)

#Register face 
class InputRegisterFace(BaseModel):
    Base64stringFaceOfUser : str
    UserName : str
    UserId: str
class OutputRegisterFace(BaseModel):
    Status : bool
@app.post("/register_face", response_model=OutputRegisterFace)
async def register_face(data : InputRegisterFace):
    decodeddata = base64.b64decode(data.Base64stringFaceOfUser)
    filepath = f"ImageFromC#/RegisterFace/{data.UserId}.jpg"
    with open(filepath, "wb") as f:
        f.write(decodeddata)
    if(filepath):
        print("✅ Image saved successfully:", filepath)
    else:
        print("Fail to open file")
    return OutputRegisterFace(Status = True)

#Check attendace
class InputCheckAttendance(BaseModel):
    Base64stringFaceOfUser : str
class OutputCheckAttendance(BaseModel):
    User_ID : list[str] #List of user id

@app.post("/check_attendance", response_model=OutputCheckAttendance)
async def check_attendance(data : InputCheckAttendance):
    decodeddata = base64.b64decode(data.Base64stringFaceOfUser)
    result = recognizer.face_recognize(decodeddata)
    timestamp = datetime.now().strftime("%H%M%S")
    hour = datetime.now().strftime("%H")
    minute = datetime.now().strftime("%M")
    second = datetime.now().strftime("%S")
    filepath = f"ImageFromC#/CheckAttendance/ImageLoop.jpg"
    User_ID_recognized = []
    with open(filepath, "wb") as f:
        f.write(decodeddata)
    if(filepath):
        print(f"{hour}/{minute}/{second}")
        for r in result["recognized"]:
            User_ID_recognized.append(r["id"])
    else:
        print("Fail to open file")
    return OutputCheckAttendance(User_ID = User_ID_recognized)
