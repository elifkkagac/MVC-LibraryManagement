import os,re,sqlite3,subprocess,urllib.parse,urllib.request,http.cookiejar
from urllib.error import HTTPError
BASE='http://127.0.0.1:5050'
jar=http.cookiejar.CookieJar()
opener=urllib.request.build_opener(urllib.request.HTTPCookieProcessor(jar))
def request(path,fields=None):
    data=None if fields is None else urllib.parse.urlencode(fields).encode()
    req=urllib.request.Request(BASE+path,data=data)
    try:
        r=opener.open(req,timeout=15);return r.status,r.geturl(),r.read().decode('utf-8','replace')
    except HTTPError as e:return e.code,e.geturl(),e.read().decode('utf-8','replace')
def token(html):
    match=re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"',html)
    if not match:match=re.search(r'value="([^"]+)"[^>]*name="__RequestVerificationToken"',html)
    assert match,'Antiforgery token not found';return match.group(1)
def post_form(path,fields):
    status,url,html=request(path)
    assert status==200,(path,status,url)
    fields={'__RequestVerificationToken':token(html),**fields}
    return request(path,fields)
status,url,body=request('/Books')
assert status==200,'anonymous book listing broken'
status,url,body=request('/Books/Create')
assert '/Login' in url,'anonymous Create not redirected to login'
status,url,body=post_form('/Register',{'UserName':'mvc_test_user','Password':'Test12345!','ConfirmPassword':'Test12345!'})
assert status==200 and '/Login' in url and 'Invalid' not in body[:300],('register',status,url)
status,url,body=post_form('/Login',{'UserName':'mvc_test_user','Password':'Test12345!'})
assert status==200 and ('/Home' in url or url.rstrip('/')==BASE),('login',status,url)
status,url,body=request('/Books/Create')
assert 'AccessDenied' in url or 'Access denied' in body,('regular-user-admin',status,url)
status,url,body=request('/BookSession')
assert status==200 and 'Saved Books' in body,('session page',status,url)
# Check a user may store an actual Book, not just load an empty session.
# Database is the working-dir SQLite file used in this CI workflow.
with sqlite3.connect('MVC/LibraryMVC.db') as db:
    db.execute("INSERT INTO Categories(Name) VALUES ('CI Session Category')")
    cat=db.execute("SELECT Id FROM Categories WHERE Name='CI Session Category' ORDER BY Id DESC LIMIT 1").fetchone()[0]
    db.execute("INSERT INTO Books(Title,ISBN,Price,PublicationDate,IsAvailable,CategoryId) VALUES (?,?,?,?,?,?)",('CI Session Book','CI-SESSION-1',25.5,'2025-01-01 00:00:00',1,cat))
    book_id=db.execute("SELECT Id FROM Books WHERE ISBN='CI-SESSION-1'").fetchone()[0]
status,url,body=request('/BookSession')
assert status==200
csrf=token(body)
status,url,body=request('/BookSession/Add',{'bookId':str(book_id),'__RequestVerificationToken':csrf})
assert status==200 and 'CI Session Book' in body and '25.50' in body,('session add',status,url)
status,url,body=request('/BookSession')
assert 'CI Session Book' in body,'session did not persist'
status,url,body=request('/BookSession')
csrf=token(body)
status,url,body=request('/BookSession/Remove',{'bookId':str(book_id),'__RequestVerificationToken':csrf})
assert status==200 and 'CI Session Book' not in body,'session remove failed'
# Elevate this test account using the project's own admin command.
env=dict(os.environ,LIBRARY_ADMIN_USER='mvc_test_user')
subprocess.run(['dotnet','run','--no-build','-c','Release','--project','MVC','--no-launch-profile','--','--make-admin'],env=env,check=True,timeout=50)
# Old cookie has no Admin role: it must be invalid until a fresh login.
status,url,body=request('/Books/Create')
assert 'AccessDenied' in url or 'Access denied' in body,'existing non-admin cookie gained Admin unexpectedly'
status,url,body=post_form('/Login',{'UserName':'mvc_test_user','Password':'Test12345!'})
assert status==200,('admin login',status,url)
status,url,body=request('/Books/Create')
assert status==200 and ('form' in body.lower()),('admin Create',status,url)
print('PASS: register, login, anonymous listing, role protection, session add/persist/remove, admin access')
