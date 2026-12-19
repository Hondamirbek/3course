t0 = 0;
tf = 5;
f = @(t, x) 0.5*sin(5*t) - 0.1*x;
h_values = [0.1, 0.2, 0.05];
fprintf('%-10s %-20s\n','иру h', 'Юјшсър e');
for i = 1:length(h_values)
    h = h_values(i);
    t = t0:h:tf;
    N = length(t);
    x_euler = zeros(1, N);
    x_euler(1) = x0;
    for k = 1:N-1
        x_euler(k+1) = x_euler(k) + h *f(t(k),x_euler(k));
    end
    x_exact = 1.09996*exp(0.1*t) - 0.002*sin(5*t) - 0.09996*cos(5*t);
    
    e = sum(abs(x_exact - x_euler));
    fprintf('%-10.3f %-20.6f\n', h, e);
end