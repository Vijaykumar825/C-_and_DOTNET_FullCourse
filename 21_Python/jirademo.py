# pip install requests
import requests
from requests.auth import HTTPBasicAuth
import json

# Jira details
JIRA_URL = "https://kumarvijay34453.atlassian.net"
EMAIL = "kumarvijay34453@gmail.com"
API_TOKEN = "ATATT3xFfGF0jTu_gLk-iEAXCBUbeNV_Oq-2IjK3ozR7owDfIOqQoMRTKlgZE8yEIWAaQ_Hqr8UnZkvFl2gSLUCR03p6U8C5hlOGid_Ow8v557OBeGiqkrnf2pmAFuo9I9t0XE_EUCf3sYnYTnnP6JV9LJfP5N7zdhgT44Y0aTBvQkuKkYzB3l0=46ABB1A7"

url = f"{JIRA_URL}/rest/api/2/issue"

headers = {
    "Accept": "application/json",
    "Content-Type": "application/json"
}

# IMPORTANT: Use valid issue type (Task/Bug OR Incident if created)
payload = {
    "fields": {
        "project": {
            "key": "SUP"   # बदलो अपने project key से
        },
        "summary": "Server is Down",
        "description": "Production server is not responding",
        "issuetype": {
            "name": "Task"   # or "Incident" if exists
        }
    }
}

response = requests.post(
    url,
    data=json.dumps(payload),
    headers=headers,
    auth=HTTPBasicAuth(EMAIL, API_TOKEN)
)

print(response.status_code)
print(response.text)

# install jira 
# pip install jira
# from jira import JIRA

# jira = JIRA(
#     server="https://kumarvijay34453.atlassian.net",
#     basic_auth=("kumarvijay34453@gmail.com", "ATATT3xFfGF0jTu_gLk-iEAXCBUbeNV_Oq-2IjK3ozR7owDfIOqQoMRTKlgZE8yEIWAaQ_Hqr8UnZkvFl2gSLUCR03p6U8C5hlOGid_Ow8v557OBeGiqkrnf2pmAFuo9I9t0XE_EUCf3sYnYTnnP6JV9LJfP5N7zdhgT44Y0aTBvQkuKkYzB3l0=46ABB1A7")
# )
# issue = jira.create_issue(fields={
#     "project": {"key": "SUP"},
#     "summary": "Database is always Down",
#     "description": "DB connection timeout problem is always theer",
#     "issuetype": {"name": "Task"}  # change if needed
# })

# print("Created issue:", issue.key)
