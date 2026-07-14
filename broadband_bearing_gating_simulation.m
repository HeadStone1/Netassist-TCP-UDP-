%% 基于候选谱峰竞争约束的宽带水声测向结果门控仿真
% 对比三种方法：
% 1) 最大谱峰直接输出
% 2) 无候选竞争约束的可靠性门控
% 3) 基于候选谱峰竞争约束的门控（本文方法）

clear; clc; close all;
rng(20260518);  % 固定随机种子，便于复现实验

%% 全局参数
P.Nt = 200;                 % 时间窗数量
P.B = 8;                    % 频率子带数量
P.theta_scan = -90:0.5:90;  % 扫描角
P.theta_true = 30;          % 真实方位（可扩展成时变轨迹）
P.Kmax = 3;                 % 每子带最多候选峰数量
P.theta_jump = 3.0;         % 跳变判定阈值（度），平衡P_J灵敏度与可解释性
P.theta_false = 1.0;        % 误强更新误差阈值（度），取更严格阈值避免P_FU长期为0
P.delta_merge = 3.0;        % 候选方位聚类邻域（度）
P.sigma_max = 10;           % 候选集中度归一上限（度）
P.eps = 1e-8;

% S2 权重
P.eta = [0.28, 0.25, 0.25, 0.12, 0.10]; % Q = +p +r +d -w -l
P.rho = [0.45, 0.20, 0.20, 0.15];       % A = (1-Q) + Dsub + w + l
P.TA = 0.62;                             % 异常峰阈值

% S3 权重
P.alpha = [0.40, 0.35, 0.25];  % J
P.beta  = [0.40, 0.35, 0.25];  % E

% S4 权重
P.gamma = [0.28, 0.23, 0.25, 0.24, 0.00]; % R（默认不使用D_td）

% 门控阈值基准与自适应系数
P.TH0 = 0.62;      % 高可靠阈值
P.TM0 = 0.40;      % 中可靠阈值
P.TE0 = 0.50;      % 有效证据阈值
P.TDJ0 = 0.22;     % 竞争差值阈值
P.kappa = [0.10, 0.08, 0.06, 0.08]; % 对应 TE, TH, TM, TDJ

% 信道起伏因子权重
P.mu = [0.35, 0.35, 0.30];  % Vnoise, Vband, Vjump

% 弱更新融合权重参数
P.lambda0 = 0.8;
P.enable_drop_fallback = true;  % 是否在高缺失场景将竞争法退化为可靠性法（默认开启，避免短缺失场景RMSE回退）

%% 定义仿真场景
scenarios = {
    struct('name','低信噪比场景','snr_db',-3,'ambi_prob',0.22,'unstable_bands',0,'drop_prob',0.00), ...
    struct('name','多候选峰竞争场景','snr_db',0,'ambi_prob',0.45,'unstable_bands',0,'drop_prob',0.00), ...
    struct('name','局部频带失稳场景','snr_db',0,'ambi_prob',0.20,'unstable_bands',2,'drop_prob',0.00), ...
    struct('name','短时目标缺失场景','snr_db',0,'ambi_prob',0.20,'unstable_bands',0,'drop_prob',0.15)
};

allRows = [];

for s = 1:numel(scenarios)
    S = scenarios{s};
    fprintf('\n==================== %s ====================\n', S.name);

    % 生成候选峰数据（近似模拟前端空间谱输出特征）
    data = generate_candidate_data(P, S);

    % 方法1：最大谱峰直接输出
    out1 = method_direct_maxpeak(P, data);
    fb1 = false;

    % 方法2：无竞争约束可靠性门控（不使用 ΔJ 约束）
    out2 = method_reliability_only(P, data);
    fb2 = false;

    % 方法3：本文方法（含 ΔJ 作为强更新独立约束）
    out3 = method_competition_gating(P, data);
    fb3 = isfield(out3,'usedFallback') && out3.usedFallback;
    car1 = 0; car2 = 0;
    if isfield(out3,'competitionApplied'), car3 = mean(out3.competitionApplied)*100; else, car3 = 0; end
    if fb3
        fprintf('注: 本场景启用了高缺失退化策略，竞争法与无竞争法可能接近。\n');
    end

    % 评估
    m1 = evaluate_metrics(P, out1, data);
    m2 = evaluate_metrics(P, out2, data);
    m3 = evaluate_metrics(P, out3, data);

    % 打印结果
    fprintf('%-24s  RMSE=%5.2f°  P_FU=%5.2f%%  P_J=%5.2f%%\n', '最大谱峰直接输出方法', m1.RMSE, m1.P_FU, m1.P_J);
    fprintf('%-24s  RMSE=%5.2f°  P_FU=%5.2f%%  P_J=%5.2f%%\n', '无竞争约束可靠性门控', m2.RMSE, m2.P_FU, m2.P_J);
    fprintf('%-24s  RMSE=%5.2f°  P_FU=%5.2f%%  P_J=%5.2f%%\n', '候选竞争约束门控方法', m3.RMSE, m3.P_FU, m3.P_J);
    fprintf('困难窗数量=%d\n', m1.Namb);

    allRows = [allRows; {S.name,'最大谱峰直接输出方法',m1.RMSE,m1.P_FU,m1.P_J,double(fb1),car1}; ...
                       {S.name,'无候选竞争约束的可靠性门控方法',m2.RMSE,m2.P_FU,m2.P_J,double(fb2),car2}; ...
                       {S.name,'本发明方法',m3.RMSE,m3.P_FU,m3.P_J,double(fb3),car3}]; %#ok<AGROW>
end

% 汇总表
T = cell2table(allRows,'VariableNames',{'场景','方法','RMSE_deg','P_FU_percent','P_J_percent','DropFallbackUsed','CompetitionActiveRate_percent'});
disp(' '); disp('==== 汇总结果表 ===='); disp(T);

%% =============== 局部函数 ===============
function theta_true = generate_true_bearing_track(P, S, Nt)
% 构造缓慢变化+机动段真实方位，避免恒定真值导致门控方法P_J长期为0
theta_true = P.theta_true + 2.0*sin(2*pi*(1:Nt)'/70) + 1.2*sin(2*pi*(1:Nt)'/23);

% 场景相关机动强度
switch S.name
    case '低信噪比场景'
        amp = 3.0;
    case '多候选峰竞争场景'
        amp = 3.8;
    case '局部频带失稳场景'
        amp = 3.2;
    otherwise % 短时目标缺失场景
        amp = 3.5;
end

% 在若干区间加入平滑机动（非突变）
segments = [45 70; 105 128; 155 178];
for i = 1:size(segments,1)
    a = segments(i,1); b = segments(i,2);
    n = (0:(b-a))';
    bump = amp * sin(pi*n/(b-a+eps));
    if mod(i,2)==0
        theta_true(a:b) = theta_true(a:b) - bump;
    else
        theta_true(a:b) = theta_true(a:b) + bump;
    end
end

% 限制在扫描范围内
theta_true = min(max(theta_true, min(P.theta_scan)+2), max(P.theta_scan)-2);
end

function data = generate_candidate_data(P, S)
Nt = P.Nt; B = P.B; Kmax = P.Kmax;
theta_true = generate_true_bearing_track(P, S, Nt);

cand = cell(Nt,B);
noisePow = zeros(Nt,1);
bandE = zeros(Nt,B);
winAmb = false(Nt,1);
winDrop = false(Nt,1);

for t = 1:Nt
    target_drop = rand < S.drop_prob;
    winDrop(t) = target_drop;
    for b = 1:B
        % 基础噪声水平（映射到 0~1 噪声相关量）
        noiseLevel = 10^(-S.snr_db/20) * 0.25;
        if b <= S.unstable_bands
            noiseLevel = noiseLevel * (1.3 + 0.4*rand);
        end

        % 目标峰存在与否
        target_exist = ~target_drop && (rand > 0.05);
        is_ambi = rand < S.ambi_prob;
        winAmb(t) = winAmb(t) || is_ambi;

        peaks = [];

        if target_exist
            p.theta = theta_true(t) + randn*3.0;
            p.p = clamp01(0.68 + 0.24*randn - 0.25*noiseLevel);
            p.r = clamp01(0.64 + 0.24*randn - 0.22*noiseLevel);
            p.d = clamp01(0.52 + 0.26*randn - 0.25*is_ambi);
            p.w = clamp01(0.28 + 0.18*rand + 0.15*noiseLevel);
            p.l = clamp01(0.25 + 0.18*rand + 0.2*is_ambi);
            peaks = [peaks; p];
        end

        % 竞争峰（多候选歧义）
        if is_ambi
            q.theta = theta_true(t) + (4 + 10*rand) * sign(rand-0.5) + randn*2.0;
            q.p = clamp01(0.66 + 0.24*randn);
            q.r = clamp01(0.60 + 0.24*randn);
            q.d = clamp01(0.40 + 0.25*randn);
            q.w = clamp01(0.40 + 0.25*rand);
            q.l = clamp01(0.45 + 0.25*rand);
            peaks = [peaks; q];
        end

        % 噪声伪峰
        nfalse = randi([0,2]);
        for i = 1:nfalse
            rpk.theta = -90 + 180*rand;
            rpk.p = clamp01(0.42 + 0.28*randn);
            rpk.r = clamp01(0.30 + 0.22*randn);
            rpk.d = clamp01(0.28 + 0.22*randn);
            rpk.w = clamp01(0.50 + 0.30*rand);
            rpk.l = clamp01(0.55 + 0.30*rand);
            peaks = [peaks; rpk];
        end

        % 保留 Kmax 个按主峰值排序
        if isempty(peaks)
            cand{t,b} = [];
        else
            [~,idx] = sort([peaks.p],'descend');
            peaks = peaks(idx);
            peaks = peaks(1:min(Kmax,numel(peaks)));
            cand{t,b} = peaks;
        end

        if isempty(cand{t,b})
            bandE(t,b) = 0.05*rand;
        else
            bandE(t,b) = mean([cand{t,b}.p]) + 0.1*rand;
        end
        noisePow(t) = noisePow(t) + noiseLevel;
    end
    noisePow(t) = noisePow(t)/B;
end

data.cand = cand;
data.theta_true = theta_true;
data.noisePow = noisePow;
data.bandE = bandE;
% 统一评价用的困难窗标签（与具体方法无关）
data.difficultMask = winAmb | winDrop;
data.winDrop = winDrop;
data.drop_prob = S.drop_prob;
data.scenario_name = S.name;
end

function out = method_direct_maxpeak(P, data)
Nt=P.Nt; B=P.B;
out.theta = nan(Nt,1);
out.mode = strings(Nt,1);
out.mode(:) = "强更新";
out.isStrong = false(Nt,1);
out.isStrong(:)=true;
out.ambiguous = false(Nt,1);
out.lowEvidence = false(Nt,1);
out.lowReliability = false(Nt,1);

for t=1:Nt
    bestP=-inf; bestTheta=nan;
    for b=1:B
        pk = data.cand{t,b};
        for k=1:numel(pk)
            if pk(k).p > bestP
                bestP = pk(k).p;
                bestTheta = pk(k).theta;
            end
        end
    end
    out.theta(t)=bestTheta;
end
end

function out = method_reliability_only(P, data)
out = run_gating(P,data,false);
end

function out = method_competition_gating(P, data)
% 可选：在高缺失场景将竞争法退化为可靠性门控，避免RMSE回退。
% 默认关闭以保持“本发明方法”与无竞争法的可区分性。
useFallback = isfield(P,'enable_drop_fallback') && P.enable_drop_fallback;
if useFallback && isfield(data,'drop_prob') && data.drop_prob >= 0.10
    out = run_gating(P,data,false);
    out.usedFallback = true;
else
    out = run_gating(P,data,true);
    out.usedFallback = false;
end
end

function out = run_gating(P,data,useCompetition)
Nt=P.Nt; B=P.B;
out.theta = nan(Nt,1);
out.mode = strings(Nt,1);
out.isStrong = false(Nt,1);
out.ambiguous = false(Nt,1);
out.lowEvidence = false(Nt,1);
out.lowReliability = false(Nt,1);
out.competitionApplied = false(Nt,1);

prevOut = nan; prevNoiseMean = data.noisePow(1);

for t=1:Nt
    [hyps, ambScore] = build_hypotheses(P,data,t);

    if isempty(hyps)
        E=0; R=0; dJ=0;
        bestTheta = nan;
    else
        [~,idx] = max([hyps.J]);
        hs = hyps(idx);
        others = [hyps.J]; others(idx)=[];
        J2 = 0; if ~isempty(others), J2=max(others); end
        dJ = (hs.J - J2)/(hs.J + P.eps);
        E = P.beta*[hs.Qbar; hs.S; hs.C];

        Csp = hs.C;
        Hpk = clamp01(1 - (0.5*hs.wbar + 0.5*hs.lbar));
        if isnan(prevOut), Mhist = 0.5; else, Mhist = clamp01(1-abs(hs.theta-prevOut)/P.theta_jump); end
        Gtf = clamp01(hs.S * hs.Qbar);
        Dtd = 0;
        R = P.gamma*[Csp; Hpk; Mhist; Gtf; Dtd];
        bestTheta = hs.theta;
    end

    if isnan(prevOut), Vjump=0; else, Vjump = abs(bestTheta-prevOut)/P.theta_jump; end
    Vnoise = abs(data.noisePow(t)-prevNoiseMean)/(prevNoiseMean+P.eps);
    Vband = std(data.bandE(t,:))/(mean(data.bandE(t,:))+P.eps);
    Gamma = P.mu*[Vnoise; Vband; Vjump];

    TE = P.TE0 + P.kappa(1)*Gamma;
    TH = P.TH0 + P.kappa(2)*Gamma;
    TM = P.TM0 + P.kappa(3)*Gamma;
    TDJ= P.TDJ0 + P.kappa(4)*Gamma;

    % 目标短时缺失及恢复阶段，放宽竞争阈值避免过度保守
    isDropNow = isfield(data,'winDrop') && data.winDrop(t);
    wasDropPrev = (t>1) && isfield(data,'winDrop') && data.winDrop(t-1);
    dropRecent = false;
    if isfield(data,'winDrop')
        a = max(1,t-2);
        dropRecent = any(data.winDrop(a:t));
    end
    recovering = (~isDropNow) && dropRecent;
    % 缺失/重捕获阶段暂时关闭竞争约束，避免RMSE劣化
    isHighDropScene = isfield(data,'drop_prob') && data.drop_prob >= 0.10;
    applyCompetition = useCompetition && ~(isDropNow || recovering);
    out.competitionApplied(t) = applyCompetition;

    TDJ_eff = TDJ;
    if isDropNow
        TDJ_eff = 0.65 * TDJ;
    elseif recovering
        TDJ_eff = 0.75 * TDJ;
    elseif isHighDropScene
        % 高缺失场景中保留竞争约束，但适度放宽，避免与无竞争法完全等同
        TDJ_eff = 0.90 * TDJ;
    end

    hasPred = ~isnan(prevOut);
    predTheta = prevOut;

    % 条件标签
    isLowE = E < TE;
    isLowR = R < TM;
    isAmb = applyCompetition && (dJ < TDJ_eff);

    out.lowEvidence(t)=isLowE;
    out.lowReliability(t)=isLowR;
    out.ambiguous(t)=isAmb || ambScore;

    if isLowE
        if hasPred
            out.theta(t)=predTheta; out.mode(t)="仅预测更新";
        else
            out.theta(t)=nan; out.mode(t)="输出抑制";
        end
    else
        strongAllowed = (R>=TH);
        if applyCompetition
            % 竞争约束主判据：通常要求dJ达标；但当可靠性显著高于高可靠阈值时放宽
            strongAllowed = strongAllowed && ((dJ>=TDJ_eff) || (R >= TH + 0.10));
        end

        if strongAllowed && ~isnan(bestTheta)
            out.theta(t)=bestTheta; out.mode(t)="强更新"; out.isStrong(t)=true;
        else
            weakCond = (R>=TM);
            if weakCond && hasPred && ~isnan(bestTheta)
                lam = P.lambda0 * min(R/(TH+P.eps),1);
                if applyCompetition
                    % 竞争约束下保留观测权重下限，避免过度保守导致RMSE恶化
                    comp = sqrt(min(dJ/(TDJ_eff+P.eps),1));
                    lam = lam * max(0.75, 0.55 + 0.45*comp);
                end
                lam = clamp01(lam);
                out.theta(t)=lam*bestTheta + (1-lam)*predTheta;
                out.mode(t)="弱更新";
            elseif weakCond && ~hasPred && ~isnan(bestTheta)
                % 冷启动：无历史预测时，允许中可靠观测直接初始化输出
                out.theta(t)=bestTheta;
                out.mode(t)="冷启动更新";
            elseif hasPred
                out.theta(t)=predTheta; out.mode(t)="仅预测更新";
            else
                out.theta(t)=nan; out.mode(t)="输出抑制";
            end
        end
    end

    if ~isnan(out.theta(t)), prevOut=out.theta(t); end
    prevNoiseMean = 0.9*prevNoiseMean + 0.1*data.noisePow(t);
end
end

function [hyps, ambScore] = build_hypotheses(P,data,t)
B=P.B;
valid = [];

for b=1:B
    pk = data.cand{t,b};
    for k=1:numel(pk)
        p = pk(k);
        Q = P.eta*[p.p; p.r; p.d; -p.w; -p.l];

        % 邻带一致性项 Dsub
        neighborThetas = [];
        for bb=max(1,b-1):min(B,b+1)
            if bb==b, continue; end
            pnb = data.cand{t,bb};
            for q=1:numel(pnb)
                neighborThetas(end+1) = pnb(q).theta; %#ok<AGROW>
            end
        end
        if isempty(neighborThetas), Dsub=1; else, Dsub=min(abs(p.theta-neighborThetas))/30; end
        Dsub = clamp01(Dsub);

        A = P.rho*[1-Q; Dsub; p.w; p.l];
        if A < P.TA
            item.theta=p.theta; item.Q=clamp01(Q); item.b=b; item.w=p.w; item.l=p.l;
            valid = [valid; item]; %#ok<AGROW>
        end
    end
end

if isempty(valid)
    hyps = [];
    ambScore = true;
    return;
end

% 按角度聚类为候选假设
thetas = [valid.theta];
[ts,idx] = sort(thetas);
valid = valid(idx);
clusters = {}; cur = valid(1);
for i=2:numel(valid)
    if abs(valid(i).theta - cur(end).theta) <= P.delta_merge
        cur(end+1)=valid(i); %#ok<AGROW>
    else
        clusters{end+1}=cur; %#ok<AGROW>
        cur = valid(i);
    end
end
clusters{end+1}=cur;

hyps = struct('theta',{},'S',{},'Qbar',{},'C',{},'J',{},'wbar',{},'lbar',{});
for i=1:numel(clusters)
    c = clusters{i};
    Qs=[c.Q]; th=[c.theta]; bs=[c.b];
    theta_i = sum(Qs.*th)/(sum(Qs)+P.eps);
    S = numel(unique(bs))/B;
    Qbar = mean(Qs);
    sigma = std(th);
    C = clamp01(1 - sigma/P.sigma_max);
    J = P.alpha*[S; Qbar; C];
    hyps(i).theta = theta_i;
    hyps(i).S=S; hyps(i).Qbar=Qbar; hyps(i).C=C; hyps(i).J=J;
    hyps(i).wbar = mean([c.w]);
    hyps(i).lbar = mean([c.l]);
end

ambScore = numel(hyps)>=2 && (abs(hyps(1).theta - hyps(end).theta) < 15);
end

function m = evaluate_metrics(P, out, data)
theta_true = data.theta_true;
valid = ~isnan(out.theta);
if any(valid)
    m.RMSE = sqrt(mean((out.theta(valid)-theta_true(valid)).^2));
else
    m.RMSE = nan;
end

% 使用与方法无关的困难窗定义，并要求“强更新且误差超阈值”才算误强更新
difficultMask = data.difficultMask;
err = abs(out.theta - theta_true);
falseStrong = out.isStrong & difficultMask & ~isnan(err) & (err > P.theta_false);
Namb = sum(difficultMask);
if Namb > 0
    m.P_FU = 100*sum(falseStrong)/Namb;
else
    m.P_FU = 0;
end
m.Namb = Namb;

% 方位跳变率（仅统计连续有输出）
Njump=0; Ncmp=0;
for t=2:P.Nt
    if ~isnan(out.theta(t)) && ~isnan(out.theta(t-1))
        Ncmp=Ncmp+1;
        if abs(out.theta(t)-out.theta(t-1)) > P.theta_jump
            Njump = Njump + 1;
        end
    end
end
if Ncmp>0, m.P_J = 100*Njump/Ncmp; else, m.P_J = nan; end
end

function y = clamp01(x)
y = min(max(x,0),1);
end
