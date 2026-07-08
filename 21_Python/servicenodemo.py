import requests
from requests.auth import HTTPBasicAuth
import json

# ServiceNow instance details
instance_url = "https://dev354529.service-now.com"
username = "admin"
password = "cVm2xCP9*=gP"

# Endpoint for incident table
url = f"{instance_url}/api/now/table/incident"

# Headers
headers = {
    "Content-Type": "application/json",
    "Accept": "application/json"
}

# Incident data
payload = {
    "short_description": "Server is always down",
    "description": "Unable to access production server",
    "urgency": "1",
    "impact": "1"
}

# Send POST request
response = requests.post(
    url,
    auth=HTTPBasicAuth(username, password),
    headers=headers,
    data=json.dumps(payload)
)

# Output response
if response.status_code == 201:
    print("Incident created successfully!")
    print(response.json())
else:
    print(f"Error: {response.status_code}")
    print(response.text)
