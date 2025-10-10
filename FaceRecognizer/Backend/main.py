from fastapi import FastAPI
from pydantic import BaseModel
import os, base64, time

app = FastAPI()
#Create and ensure the image vault sent from C# MAUI 
os.makedirs("FaceRecognizer/FaceRecognizer/Backend/ImageFromC#/RegisterFace",exist_ok=True)
os.makedirs("FaceRecognizer/FaceRecognizer/Backend/ImageFromC#/CheckAttendance",exist_ok=True)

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
    filepath = f"FaceRecognizer/FaceRecognizer/Backend/ImageFromC#/RegisterFace{data.UserId}.jpg"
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
    Status : bool 
   # UserName : str
   # UserID : str

@app.post("/check_attendance", response_model=OutputCheckAttendance)
async def check_attendance(data : InputCheckAttendance):
    decodeddata = base64.b64decode(data.Base64stringFaceOfUser)
    filepath = f"FaceRecognizer/FaceRecognizer/Backend/ImageFromC#/CheckAttendance/{data.UserId}.jpg"
    with open(filepath, "wb") as f:
        f.write(decodeddata)
    if(filepath):
        print(f"{time}", filepath)
    else:
        print("Fail to open file")
    return OutputCheckAttendance(Status = True)