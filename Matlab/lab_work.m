
    clc; clear; close all;
    %%Задане 1
    tspan1 = [1 2];
    t0_1 = 1;
    y0_1 = [14; 16]; 
    
    [t1, Y_num] = ode45(@sys1, tspan1, y0_1);
    
    % Аналитическое решение
    ln_val = log(abs((15*t0_1 + 1)/(15*t0_1 - 1)));
    der_val = -30 / (225*t0_1^2 - 1);
    
    A1 = [1, ln_val; 0, der_val];
    B1 = [14; 16];
    C_res1 = A1 \ B1;
    C1 = C_res1(1); C2 = C_res1(2);
    
    y_exact1 = C1 + C2 * log(abs((15*t1 + 1)./(15*t1 - 1)));
    dy_exact1 = C2 * (-30 ./ (225*t1.^2 - 1));

    % График 1: 2 компонента (y и y')
    figure('Name', 'ДУ №1: x1 и x2');
    plot(t1, Y_num(:,1), 'bo'); hold on; % x1 числ
    plot(t1, y_exact1, 'b-', 'LineWidth', 1.5); % x1 аналит
    plot(t1, Y_num(:,2), 'ro'); % x2 числ
    plot(t1, dy_exact1, 'r--', 'LineWidth', 1.5); % x2 аналит
    grid on;
    title('ДУ №1: x1(y) и x2(y'')');
    legend('x1 (числ)', 'x1 (аналит)', 'x2 (числ)', 'x2 (аналит)');

    %Задание 2
    tspan2 = [0 2];
    y0_2 = [1; 1; 1];
    
    [t2, Y_num2] = ode45(@sys2, tspan2, y0_2);
    
    % Коэффициенты
    A2 = [ 1,  0,  0; -1,  1,  0; 1, -2,  2];
    B2 = [1; 1; 1];
    C_res2 = A2 \ B2;
    K1 = C_res2(1); K2 = C_res2(2); K3 = C_res2(3);
    
    % Расчет аналитических производных (x1, x2, x3)
    P = @(t) K1 + K2*t + K3*t.^2 + (t.^3)/6;
    dP = @(t) K2 + 2*K3*t + (t.^2)/2;
    ddP = @(t) 2*K3 + t;

    y_exact2 = P(t2) .* exp(-t2);                          % x1
    dy_exact2 = (dP(t2) - P(t2)) .* exp(-t2);              % x2
    ddy_exact2 = (ddP(t2) - 2*dP(t2) + P(t2)) .* exp(-t2); % x3
    
    % График 2: 3 компонента (y, y', y'')
    figure('Name', 'ДУ №2: x1, x2 и x3');
    plot(t2, Y_num2(:,1), 'bo'); hold on; % x1
    plot(t2, y_exact2, 'b-');
    plot(t2, Y_num2(:,2), 'go'); % x2
    plot(t2, dy_exact2, 'g-');
    plot(t2, Y_num2(:,3), 'ro'); % x3
    plot(t2, ddy_exact2, 'r-');
    
    grid on;
    title('ДУ №2: x1(y), x2(y''), x3(y'''')');
    legend('x1 числ', 'x1 аналит', 'x2 числ', 'x2 аналит', 'x3 числ', 'x3 аналит');





