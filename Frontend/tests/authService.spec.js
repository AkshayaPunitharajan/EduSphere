describe('AuthService', function () {
  var AuthService, $httpBackend, $window, API;

  beforeEach(module('schoolApp.core'));
  beforeEach(inject(function (_AuthService_, _$httpBackend_, _$window_, API_URL) {
    AuthService = _AuthService_; $httpBackend = _$httpBackend_; $window = _$window_; API = API_URL;
    $window.localStorage.removeItem('school.session');
  }));
  afterEach(function () { $window.localStorage.removeItem('school.session'); });

  function loginAs(role) {
    $httpBackend.expectPOST(API + '/auth/login', { email: 'a@b.com', password: 'pw' })
      .respond(200, { token: 'jwt-123', name: 'Asha', role: role });
    AuthService.login('a@b.com', 'pw');
    $httpBackend.flush();
  }

  it('stores the session after a successful login', function () {
    loginAs('Teacher');
    expect(AuthService.isAuthenticated()).toBe(true);
    expect(AuthService.getToken()).toBe('jwt-123');
    expect(AuthService.getName()).toBe('Asha');
  });

  it('does not store a session when login fails with 401', function () {
    var error;
    $httpBackend.expectPOST(API + '/auth/login').respond(401, { message: 'Invalid email or password.' });
    AuthService.login('a@b.com', 'bad').catch(function (e) { error = e; });
    $httpBackend.flush();
    expect(error.status).toBe(401);
    expect(AuthService.isAuthenticated()).toBe(false);
    expect(AuthService.getToken()).toBeNull();
  });

  it('identifies a Teacher', function () {
    loginAs('Teacher');
    expect(AuthService.isTeacher()).toBe(true);
    expect(AuthService.isStudent()).toBe(false);
  });

  it('identifies a Student', function () {
    loginAs('Student');
    expect(AuthService.isStudent()).toBe(true);
    expect(AuthService.isTeacher()).toBe(false);
  });

  it('logout() clears the session', function () {
    loginAs('Student');
    AuthService.logout();
    expect(AuthService.isAuthenticated()).toBe(false);
    expect(AuthService.getRole()).toBeNull();
  });

  it('register() posts the new account details', function () {
    var user = { name: 'Ravi', dateOfBirth: '2000-01-01', designation: 'Student', email: 'r@x.com', password: 'password1' };
    $httpBackend.expectPOST(API + '/auth/register', user).respond(201, { id: 3 });
    var out;
    AuthService.register(user).then(function (d) { out = d; });
    $httpBackend.flush();
    expect(out.id).toBe(3);
  });
});
