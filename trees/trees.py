import pandas as pd
import requests
from sklearn.ensemble import RandomForestClassifier

# 1. Načti dataset
df = pd.read_csv("frogs_data.csv")



df.columns = df.columns.str.strip()
print(df.columns)
x = df.filter(like="MFCCs_")
#print(df)
#print(df.columns)
print(x)

y = df["Species"]

# Create the model with chosen parameters
model = RandomForestClassifier(n_estimators=300, random_state=42)

# Train (fit) the model on your dataset
model.fit(x, y)

# Načti testovací data z API
api_ip = "13.53.198.183"  # ← nahraď skutečnou IP adresou, pokud ji máš jinou
response = requests.get(f"http://{api_ip}/get_frogs")
test_data = pd.DataFrame(response.json())

# Vyčisti názvy sloupců (odstraň případné mezery)
test_data.columns = test_data.columns.str.strip()

# Predikuj druhy žab
predictions = model.predict(test_data)

# Odešli výsledek zpět
submission = list(predictions)
post_response = requests.post(
    f"http://{api_ip}/submit_frogs",
    headers={"Content-Type": "application/json"},
    json=submission
)

# 8. Výpis odpovědi serveru
print("Odpověď serveru:", post_response.text)
