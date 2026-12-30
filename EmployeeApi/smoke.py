"""Run against a local development instance using python smoke.py."""
import json
import secrets
from urllib.request import Request, urlopen
from urllib.error import HTTPError

url = "http://localhost:5050/api/employees"

def call(method, path, status, data=None):
    payload = json.dumps(data).encode() if data is not None else None
    request = Request(url + path, payload, {"Content-Type": "application/json"}, method=method)
    try:
        response = urlopen(request, timeout=10)
    except HTTPError as error:
        response = error
    with response:
        body = response.read()
        assert response.status == status, (response.status, body)
        print(method, path or "/", status)
        return json.loads(body) if body else None

mobile = "05" + str(secrets.randbelow(10**8)).zfill(8)
original = {"fullname": "نبيل علي", "mobile": mobile}
updated = {"fullname": "Nabeel Omar", "mobile": "+966" + mobile[1:]}
errors = call("POST", "", 400, {"fullname": " ", "mobile": "abc"})
assert set(errors["errors"]) == {"Fullname", "Mobile"}
call("POST", "", 400, {})
call("POST", "", 400, dict(original, fullname="x" * 101))
item = call("POST", "", 201, original)
key = item["id"]
conflict = call("POST", "", 409, original)
assert "Mobile" in conflict["errors"]
path = f"/{key}"
assert item == dict(original, id=key)
assert item in call("GET", "", 200)
call("PUT", path, 400, dict(updated, mobile="x"))
assert call("GET", path, 200) == item
call("PUT", path, 204, updated)
assert call("GET", path, 200) == dict(updated, id=key)
call("DELETE", path, 204)
call("GET", path, 404)
call("PUT", path, 404, original)
call("DELETE", path, 404)
print("PASS")
