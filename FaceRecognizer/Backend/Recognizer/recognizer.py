from deepface import DeepFace
import cv2, os, numpy as np

def face_recognize(img_bytes : str):
    npimg = np.frombuffer(img_bytes, np.uint8)
    frame = cv2.imdecode(npimg, cv2.IMREAD_COLOR)
    detections = DeepFace.extract_faces(img_path=frame, enforce_detection=False)
    
    recognized_faces = []
    for face in detections:
        face_img = np.array(face["face"] * 255, dtype=np.uint8)
        
        result = DeepFace.find(img_path=face_img, db_path="ImageFromC#/RegisterFace/", enforce_detection=False)
        if len(result) > 0 and len(result[0]) > 0:
            best = result[0].iloc[0]
            path = best["identity"]
            user_id = os.path.splitext(os.path.basename(path))[0]
            recognized_faces.append({"id": user_id})
    return {"recognized": recognized_faces}