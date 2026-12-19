function laba()
    % ПАРАМЕТРЫ ОБЛАСТИ ДЛЯ ВАРИАНТА 10
    a1_min = -3; a1_max = 3;
    a2_min = -2; a2_max = 4;

    %% 1. ПОДГОТОВКА СЕТКИ И ДАННЫХ
    [a1_grid, a2_grid] = meshgrid(linspace(a1_min, a1_max, 400), ...
                                  linspace(a2_min, a2_max, 400));
    z1 = a1_grid.^2 + 4 .* (a2_grid - 3).^2;
    z2 = 4 .* a1_grid.^2 + a2_grid.^2;

    %% --- НОВЫЙ ГРАФИК: ПРОСТРАНСТВО РЕШЕНИЙ (БЕЗ ЛИНИИ ПАРЕТО) ---
    figure('Color', 'w', 'Name', 'Пространство решений', 'Position', [50, 400, 500, 500]);
    hold on;
    contour(a1_grid, a2_grid, z1, 20, 'b'); % Синие изолинии Ф1
    contour(a1_grid, a2_grid, z2, 20, 'r'); % Красные изолинии Ф2
    plot(0, 3, 'bo', 'MarkerFaceColor', 'b'); % Минимум Ф1
    plot(0, 0, 'ro', 'MarkerFaceColor', 'r'); % Минимум Ф2
    xlim([a1_min, a1_max]); ylim([a2_min, a2_max]);
    xlabel('\alpha_1'); ylabel('\alpha_2');
    title('Пространство решений');
    grid on; hold off;

    %% 2. ГРАФИКИ АНАЛИТИЧЕСКОЙ КРИВОЙ ПАРЕТО
    figure('Color', 'w', 'Name', 'Аналитика', 'Position', [100, 100, 1100, 500]);

    % Пространство параметров (с линией Парето)
    subplot(1, 2, 1); hold on;
    contour(a1_grid, a2_grid, z1, 20, 'b'); 
    contour(a1_grid, a2_grid, z2, 20, 'r'); 
    
    a1_an = zeros(1, 100); 
    a2_an = linspace(0, 3, 100); 
    plot(a1_an, a2_an, 'k-', 'LineWidth', 3); % Черная линия Парето
    plot(0, 3, 'bo', 'MarkerFaceColor', 'b'); 
    plot(0, 0, 'ro', 'MarkerFaceColor', 'r'); 
    xlim([a1_min, a1_max]); ylim([a2_min, a2_max]);
    xlabel('\alpha_1'); ylabel('\alpha_2');
    title('Пространство параметров (Множества уровней)'); grid on;

    % Пространство критериев
    subplot(1, 2, 2);
    f1_an = a1_an.^2 + 4 .* (a2_an - 3).^2;
    f2_an = 4 .* a1_an.^2 + a2_an.^2;
    plot(f1_an, f2_an, 'k-', 'LineWidth', 3);
    xlabel('\Phi_1'); ylabel('\Phi_2');
    title('Пространство критериев (Аналитически)'); grid on;

    %% 3. АППРОКСИМАЦИЯ РЕШЕТКОЙ И ЛП-TAU
    N_values = [2000, 4000, 6000];

    for n = N_values
        % --- Кубическая решетка ---
        m_side = floor(sqrt(n));
        [A1, A2] = meshgrid(linspace(a1_min, a1_max, m_side), linspace(a2_min, a2_max, m_side));
        pts = [A1(:), A2(:)];
        scr = [pts(:,1).^2 + 4.*(pts(:,2)-3).^2, 4.*pts(:,1).^2 + pts(:,2).^2];
        idx_g = get_pareto(scr);

        % --- Соболь ---
        p = sobolset(2, 'Skip', 1); 
        s_raw = net(p, n);
        s_pts = [a1_min + (a1_max-a1_min)*s_raw(:,1), a2_min + (a2_max-a2_min)*s_raw(:,2)];
        s_scr = [s_pts(:,1).^2 + 4.*(s_pts(:,2)-3).^2, 4.*s_pts(:,1).^2 + s_pts(:,2).^2];
        idx_s = get_pareto(s_scr);

        % Отрисовка результатов численных методов
        figure('Name', ['N = ' num2str(n)], 'Color', 'w');
        subplot(2,2,1); hold on; plot(pts(:,1), pts(:,2), '.', 'Color', [0.8 0.8 0.8]);
        plot(pts(idx_g,1), pts(idx_g,2), 'r.'); title(['Решетка Параметры N=' num2str(n)]); grid on;
        
        subplot(2,2,2); hold on; plot(scr(:,1), scr(:,2), '.', 'Color', [0.8 0.8 0.8]);
        plot(scr(idx_g,1), scr(idx_g,2), 'r.'); title('Решетка Критерии'); grid on;

        subplot(2,2,3); hold on; plot(s_pts(:,1), s_pts(:,2), '.', 'Color', [0.8 0.8 0.8]);
        plot(s_pts(idx_s,1), s_pts(idx_s,2), 'b.'); title('Соболь Параметры'); grid on;

        subplot(2,2,4); hold on; plot(s_scr(:,1), s_scr(:,2), '.', 'Color', [0.8 0.8 0.8]);
        plot(s_scr(idx_s,1), s_scr(idx_s,2), 'b.'); title('Соболь Критерии'); grid on;
    end
end

% Функция поиска Парето
function idx = get_pareto(scores)
    [sorted, s_idx] = sortrows(scores, 1);
    keep = false(size(scores, 1), 1);
    min_f2 = inf;
    for i = 1:size(scores, 1)
        if sorted(i, 2) < min_f2
            keep(i) = true;
            min_f2 = sorted(i, 2);
        end
    end
    idx = s_idx(keep);
end